param(
    [ValidateSet('full', 'refresh')]
    [string]$Mode = 'refresh',
    [string]$Root = ''
)

# TokenSaver - builds a persistent, structured project knowledge graph (JSON).
# Output : .opencode/skills/token-saver/graph/knowledge-graph.json
# State  : .opencode/skills/token-saver/graph/state.json
#
# The graph is incrementally maintainable: only files whose stamp (last-write + length)
# changed are re-parsed; nodes/edges originating from deleted files are removed.
#
# Supporting script for the TokenSaver skill (SKILL.md). Run by the agent, not by OpenCode.

$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
if ([string]::IsNullOrWhiteSpace($Root)) {
    $Root = (Resolve-Path (Join-Path $scriptDir '..\..\..\..')).Path
}
$Root = (Resolve-Path $Root).Path
$GraphDir = Join-Path $Root '.opencode\skills\token-saver\graph'
$GraphPath = Join-Path $GraphDir 'knowledge-graph.json'
$StatePath = Join-Path $GraphDir 'state.json'
if (-not (Test-Path $GraphDir)) { New-Item -ItemType Directory -Path $GraphDir -Force | Out-Null }

$SkipDirs = @('bin', 'obj', 'Migrations', 'node_modules', '.git', '.vs', 'docs', '.opencode', 'Local Assets', 'TestResults')

function Get-Rel($full) { $full.Substring($Root.Length + 1).Replace('\', '/') }

function Get-Stamp($rel) {
    $fi = [System.IO.FileInfo](Join-Path $Root $rel)
    return ([long]$fi.LastWriteTimeUtc.Ticks).ToString() + ':' + $fi.Length
}

$script:Cache = @{}
function Get-Text($rel) {
    if (-not $script:Cache.ContainsKey($rel)) {
        [void]($script:Cache[$rel] = [System.IO.File]::ReadAllText((Join-Path $Root $rel)))
    }
    return $script:Cache[$rel]
}

function Get-CsFiles {
    $all = New-Object System.Collections.Generic.List[string]
    $stack = New-Object System.Collections.Generic.Stack[string]
    $stack.Push($Root) | Out-Null
    while ($stack.Count -gt 0) {
        $dir = $stack.Pop()
        foreach ($d in [System.IO.Directory]::GetDirectories($dir)) {
            $leaf = Split-Path -Leaf $d
            if ($SkipDirs -contains $leaf) { continue }
            if ($leaf.StartsWith('.') -and $leaf -ne '.opencode') { continue }
            $null = $stack.Push($d)
        }
        foreach ($f in [System.IO.Directory]::GetFiles($dir)) {
            if ([System.IO.Path]::GetExtension($f).ToLowerInvariant() -eq '.cs') {
                [void]$all.Add((Get-Rel $f))
            }
        }
    }
    $all.Sort([StringComparer]::Ordinal)
    return $all
}

function Get-MatchingClose($text, $openIndex) {
    $level = 1
    $i = $openIndex + 1
    $inString = $false
    $esc = $false
    $n = $text.Length
    while ($i -lt $n) {
        $c = $text[$i]
        if ($esc) { $esc = $false; $i++; continue }
        if ($c -eq '\\') { $esc = $true; $i++; continue }
        if ($inString) {
            if ($c -eq '"') { $inString = $false }
            $i++; continue
        }
        if ($c -eq '"') { $inString = $true; $i++; continue }
        if ($c -eq '{') { $level++ }
        elseif ($c -eq '}') { $level--; if ($level -eq 0) { return $i } }
        $i++
    }
    return -1
}

function Get-LineNumber($text, $index) {
    return ($text.Substring(0, $index) -split "`n").Count
}

# --- type declarations -------------------------------------------------------
function Get-FileTypes($rel) {
    $text = Get-Text $rel
    $nsRx = [regex]'(?ms)namespace\s+([\w\.]+)'
    # matches class/record/interface/enum/struct declarations, whether they end with '{' (body) or ';' (positional record / empty)
    $typeRx = [regex]'(?ms)^\s*(?:(?:public|internal|private|protected|file)\s+)?(?:(?:sealed|abstract|static|partial|readonly|unsafe)\s+)*\s*(class|record|interface|enum|struct)\s+(\w+)(?:\s*<[^>]*>)?(?:\s*\([^)]*\))?(?:\s*:\s*([^{;]*?))?\s*([;{])'
    $nsMatches = @($nsRx.Matches($text) | ForEach-Object { [pscustomobject]@{ Index = $_.Index; Ns = $_.Groups[1].Value } } | Sort-Object Index)
    $types = @()
    foreach ($m in $typeRx.Matches($text)) {
        $kind = $m.Groups[1].Value
        $name = $m.Groups[2].Value
        $inheritance = (($m.Groups[3].Value -replace '\s+', ' ').Trim())
        $terminator = $m.Groups[4].Value
        $openIdx = -1
        $closeIdx = -1
        if ($terminator -eq '{') {
            $openIdx = $m.Index + $m.Length - 1
            $closeIdx = Get-MatchingClose $text $openIdx
        }
        $ns = ''
        $searchIdx = if ($openIdx -ge 0) { $openIdx } else { $m.Index + $m.Length }
        foreach ($nm in $nsMatches) {
            if ($nm.Index -lt $searchIdx) { $ns = $nm.Ns } else { break }
        }
        $base = ''
        $ifaces = @()
        if ($inheritance) {
            $first = (($inheritance -split '[,\s<]+')[0])
            if ($first -and $first -notmatch '^I') { $base = $first }
            foreach ($im in [regex]::Matches($inheritance, '\b(I[\w\.]+)\b')) { $ifaces += $im.Groups[1].Value }
        }
        $types += @{
            Name = $name; Kind = $kind; Namespace = $ns; File = $rel; Inheritance = $inheritance
            Base = $base; Interfaces = $ifaces; Open = $openIdx; Close = $closeIdx
            StartLine = (Get-LineNumber $text $m.Index)
            EndLine = $(if ($closeIdx -ge 0) { Get-LineNumber $text $closeIdx } else { 0 })
            methods = @(); properties = @()
        }
    }
    return $types
}

# --- members (methods / properties) inline on the type -----------------------
function Get-FileMembers($rel, $types) {
    $text = Get-Text $rel
    foreach ($t in $types) {
        $body = if ($t.Close -gt $t.Open) { $text.Substring($t.Open + 1, $t.Close - $t.Open - 1) } else { '' }
        $methods = @()
        $methodRx = [regex]'(?ms)^[ \t]*(?:(?:public|internal|private|protected)\s+)?(?:(?:static|async|virtual|override|abstract|sealed|new|extern)\s+)*([\w<>,\[\]\?\.]+)\s+(\w+)\s*\(([^)]*)\)'
        foreach ($m in $methodRx.Matches($body)) {
            $nm = $m.Groups[2].Value
            if ($nm -eq 'operator' -or $nm -like 'get_*' -or $nm -like 'set_*') { continue }
            $methods += [pscustomobject]@{
                name = $nm; returnType = $m.Groups[1].Value; parameters = $m.Groups[3].Value
                signature = "$($m.Groups[1].Value) $($m.Groups[2].Value)($($m.Groups[3].Value))"
            }
        }
        $properties = @()
        $propRx = [regex]'(?ms)^[ \t]*(?:(?:public|internal|private|protected)\s+)?(?:(?:static|virtual|override|abstract|sealed|new)\s+)*([\w<>,\[\]\?\.]+)\s+(\w+)\s*\{[^}]*?(?:get|set)'
        foreach ($m in $propRx.Matches($body)) {
            $properties += [pscustomobject]@{ name = $m.Groups[2].Value; type = $m.Groups[1].Value }
        }
        $t['methods'] = $methods
        $t['properties'] = $properties
    }
    return $types
}

# --- endpoints (controllers) --------------------------------------------------
function Get-InvokedCommand($lines, $startIndex) {
    for ($j = $startIndex + 1; $j -lt [math]::Min($startIndex + 40, $lines.Count); $j++) {
        $m = [regex]::Match($lines[$j], 'new\s+(\w+(?:Command|Query))\s*\(')
        if ($m.Success) { return $m.Groups[1].Value }
    }
    return ''
}

function Get-Endpoints($rel) {
    $text = Get-Text $rel
    $ctrlName = [System.IO.Path]::GetFileNameWithoutExtension($rel)
    $token = $ctrlName -replace 'Controller$', ''
    $baseRoute = 'api/' + $token.ToLowerInvariant()
    $lines = $text -split "`r?`n"
    $classStart = -1
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match '^\s*public\s+(?:sealed\s+)?(?:abstract\s+)?(?:partial\s+)?class\s+' + [regex]::Escape($ctrlName)) { $classStart = $i; break }
    }
    if ($classStart -lt 0) { return @() }
    $head = ($lines[0..[math]::Max(0, $classStart - 1)]) -join "`n"
    $br = [regex]::Match($head, '\[Route\("([^"]*)"\)\]')
    if ($br.Success) { $baseRoute = $br.Groups[1].Value.Replace('[controller]', $token).Trim('/') }

    $endpoints = @()
    $pending = @{ verb = ''; route = ''; auth = '' }
    for ($i = $classStart; $i -lt $lines.Count; $i++) {
        $ln = $lines[$i]
        $m = [regex]::Match($ln, '\[Http(Get|Post|Put|Patch|Delete)(?:\("([^"]*)"\))?\]')
        if ($m.Success) { $pending.verb = $m.Groups[1].Value.ToUpperInvariant(); if ($m.Groups[2].Success) { $pending.route = $m.Groups[2].Value } }
        $mr = [regex]::Match($ln, '\[Route\("([^"]*)"\)\]')
        if ($mr.Success) { $pending.route = $mr.Groups[1].Value }
        if ($ln -match '\[AllowAnonymous\]') { $pending.auth = 'anonymous' }
        $ma = [regex]::Match($ln, '\[Authorize\(Policy\s*=\s*(?:Policies\.)?(\w+)\)\]')
        if ($ma.Success) { $pending.auth = 'policy:' + $ma.Groups[1].Value }
        $mar = [regex]::Match($ln, '\[Authorize\(Roles\s*=\s*([^\)]*)\)\]')
        if ($mar.Success) { $pending.auth = 'roles:' + $mar.Groups[1].Value.Trim() }
        if ($ln -match '^\s*\[Authorize\]') { if (-not $pending.auth) { $pending.auth = 'authenticated' } }
        $mm = [regex]::Match($ln, 'public\s+(?:async\s+)?[\w<>,\[\]\?\. ]+\s+(\w+)\s*\(')
        if ($mm.Success -and $pending.verb) {
            $action = $mm.Groups[1].Value
            $route = $pending.route
            if ($route.StartsWith('~/')) { $route = $route.Substring(2) }
            if ($route.StartsWith('/')) { $route = $route.TrimStart('/') }
            elseif ($route) { $route = $baseRoute + '/' + $route.Trim('/') }
            else { $route = $baseRoute }
            $auth = if ($pending.auth) { $pending.auth } else { 'authenticated' }
            $invoked = Get-InvokedCommand $lines $i
            $endpoints += [pscustomobject]@{
                Verb = $pending.verb; Route = '/' + $route; Controller = $ctrlName; Action = $action
                Auth = $auth; Invoked = $invoked; File = $rel
            }
            $pending = @{ verb = ''; route = ''; auth = '' }
        }
    }
    return $endpoints
}

# --- dependency injection registrations ---------------------------------------
function Get-DiRegistrations($rel) {
    $text = Get-Text $rel
    $regs = @()
    foreach ($m in [regex]::Matches($text, 'services\.Add(Scoped|Transient|Singleton)<([^,>]+),\s*([^,>]+)>')) {
        $svc = (($m.Groups[2].Value -split '<|,|\s')[0])
        $impl = (($m.Groups[3].Value -split '<|,|\s|`')[0])
        $regs += [pscustomobject]@{ Service = $svc; Implementation = $impl; Lifetime = $m.Groups[1].Value; File = $rel }
    }
    foreach ($m in [regex]::Matches($text, 'services\.Add(Scoped|Transient|Singleton)<([^,>]+)>\s*\(')) {
        $svc = (($m.Groups[2].Value -split '<|,|\s')[0])
        $regs += [pscustomobject]@{ Service = $svc; Implementation = ''; Lifetime = $m.Groups[1].Value; File = $rel }
    }
    foreach ($m in [regex]::Matches($text, 'AddDbContext<(\w+)>')) {
        $regs += [pscustomobject]@{ Service = $m.Groups[1].Value; Implementation = 'AppDbContext'; Lifetime = 'Scoped'; File = $rel }
    }
    return $regs
}

# --- entity FK detection ------------------------------------------------------
function Get-EntityFks($rel) {
    $text = Get-Text $rel
    $fks = @()
    foreach ($m in [regex]::Matches($text, 'public\s+Guid\??\s+(\w+Id)\b')) { $fks += $m.Groups[1].Value }
    return @($fks | Select-Object -Unique)
}

# ============================================================================

$allFiles = Get-CsFiles
$current = @{}
foreach ($f in $allFiles) { $current[$f] = Get-Stamp $f }

$old = @{}
if ($Mode -eq 'refresh' -and (Test-Path $StatePath)) {
    try {
        $state = Get-Content $StatePath -Raw | ConvertFrom-Json
        foreach ($p in $state.files.PSObject.Properties) { $old[$p.Name] = [string]$p.Value }
    } catch { $old = @{} }
}

$changed = New-Object System.Collections.Generic.List[string]
$deleted = New-Object System.Collections.Generic.List[string]
if ($Mode -eq 'full' -or $old.Count -eq 0) {
    $changed.AddRange([string[]]$allFiles)
} else {
    foreach ($f in $allFiles) {
        if (-not $old.ContainsKey($f) -or $old[$f] -ne $current[$f]) { $changed.Add($f) }
    }
    foreach ($k in $old.Keys) { if (-not $current.ContainsKey($k)) { $deleted.Add($k) } }
}

# Load previous graph for incremental merge
$prevNodes = @()
$prevEdges = @()
if ($Mode -eq 'refresh' -and (Test-Path $GraphPath)) {
    try {
        $prev = Get-Content $GraphPath -Raw | ConvertFrom-Json
        $prevNodes = @($prev.nodes)
        $prevEdges = @($prev.edges)
    } catch { $prevNodes = @(); $prevEdges = @() }
}

# Index previous nodes by sourceFile so we can drop stale ones from deleted/changed files
$srcIndex = @{}
foreach ($n in $prevNodes) {
    $sf = if ($n.PSObject.Properties.Name -contains 'sourceFile') { $n.sourceFile } else { $null }
    if ($sf) {
        if (-not $srcIndex.ContainsKey($sf)) { $srcIndex[$sf] = New-Object System.Collections.Generic.List[string] }
        $null = $srcIndex[$sf].Add($n.id)
    }
}

$dropIds = New-Object System.Collections.Generic.HashSet[string]
foreach ($d in $deleted) {
    if ($srcIndex.ContainsKey($d)) { foreach ($id in $srcIndex[$d]) { $null = $dropIds.Add($id) } }
}
foreach ($c in $changed) {
    if ($srcIndex.ContainsKey($c)) { foreach ($id in $srcIndex[$c]) { $null = $dropIds.Add($id) } }
}
$liveNodes = @($prevNodes | Where-Object { -not $dropIds.Contains($_.id) })
$liveEdges = @($prevEdges | Where-Object { -not $dropIds.Contains($_.from) -and -not $dropIds.Contains($_.to) })

# Re-parse changed/added files
$newNodes = @()
$newEdges = @()
$featureRoot = 'SBRS.Application/Features/'

function Add-Edge($from, $to, $relation) {
    $script:newEdges += [pscustomobject]@{ from = $from; to = $to; relation = $relation }
}

function Type-Id($kind, $ns, $name) { "type:${kind}:${ns}.${name}" }

foreach ($rel in $changed) {
    $types = Get-FileTypes $rel
    $types = Get-FileMembers $rel $types
    $endpoints = Get-Endpoints $rel
    $diRegs = Get-DiRegistrations $rel
    $fks = Get-EntityFks $rel
    $isEntityFile = $rel -like 'SBRS.Domain/Entities/*.cs'

    # file node
    $fileId = "file:$rel"
    $newNodes += [pscustomobject]@{ id = $fileId; type = 'file'; path = $rel; label = [System.IO.Path]::GetFileName($rel); sourceFile = $rel }

    $fileTypeIds = @()
    foreach ($t in $types) {
        $tid = Type-Id $t.Kind $t.Namespace $t.Name
        $fileTypeIds += $tid
        $node = @{
            id = $tid; type = $t.Kind; name = $t.Name; namespace = $t.Namespace; file = $rel
            base = $t.Base; interfaces = $t.Interfaces; methods = $t.methods; properties = $t.properties
            sourceFile = $rel
        }
        # roles
        if ($t.Name -match '^I\w+Repository$') { $node.role = 'repository-interface' }
        elseif ($t.Name -match '\w+Repository$' -and $t.Kind -eq 'class') { $node.role = 'repository-impl' }
        if ($t.Name -match 'Controller$') { $node.role = 'controller' }
        if ($t.Name -match 'Entity$' -or $isEntityFile) { $node.role = 'entity' }
        if ($t.Name -match '(Command|Query)$') { $node.role = 'operation' }
        if ($t.Name -match 'Handler$') { $node.role = 'handler' }
        if ($t.Name -match 'Validator$') { $node.role = 'validator' }
        $newNodes += [pscustomobject]$node

        Add-Edge $fileId $tid 'defines'

        if ($t.Base) { Add-Edge $tid (Type-Id 'class' '' $t.Base) 'extends' }
        foreach ($iface in $t.Interfaces) { Add-Edge $tid (Type-Id 'interface' '' $iface) 'implements' }
    }
    # endpoints
    foreach ($e in $endpoints) {
        $eid = "endpoint:$($e.Controller).$($e.Action)"
        $newNodes += [pscustomobject]@{
            id = $eid; type = 'endpoint'; verb = $e.Verb; route = $e.Route; controller = $e.Controller
            action = $e.Action; auth = $e.Auth; invoked = $e.Invoked; sourceFile = $rel
        }
        Add-Edge (Type-Id 'class' '' $e.Controller) $eid 'exposes'
        if ($e.Invoked) { Add-Edge $eid (Type-Id 'class' '' $e.Invoked) 'invokes' }
    }

    # DI
    foreach ($d in $diRegs) {
        $did = "di:$($d.Service)"
        $newNodes += [pscustomobject]@{
            id = $did; type = 'di'; service = $d.Service; implementation = $d.Implementation; lifetime = $d.Lifetime; sourceFile = $d.File
        }
        if ($d.Implementation) { Add-Edge $did (Type-Id 'class' '' $d.Implementation) 'registers' }
        Add-Edge $did (Type-Id 'interface' '' $d.Service) 'registers-service'
    }

    # entities + FKs
    foreach ($t in $types) {
        if ($t.Name -match 'Entity$' -or $isEntityFile) {
            $eid = "entity:$($t.Name)"
            $newNodes += [pscustomobject]@{ id = $eid; type = 'entity'; name = $t.Name; typeRef = Type-Id $t.Kind $t.Namespace $t.Name; fks = $fks; sourceFile = $rel }
            Add-Edge (Type-Id $t.Kind $t.Namespace $t.Name) $eid 'isEntity'
            foreach ($fk in $fks) {
                $target = $fk -replace 'Id$', ''
                Add-Edge $eid ("entity:" + $target) 'fk'
            }
        }
    }

    # feature membership
    if ($rel.StartsWith($featureRoot)) {
        $rest = $rel.Substring($featureRoot.Length)
        $idx = $rest.IndexOf('/')
        if ($idx -ge 0) {
            $feat = $rest.Substring(0, $idx)
            $fid = "feature:$feat"
            $newNodes += [pscustomobject]@{ id = $fid; type = 'feature'; name = $feat; path = ($featureRoot + $feat); sourceFile = $rel }
            Add-Edge $fid $fileId 'contains'
        }
    }
}

# Merge new into live, dedup by id (new wins)
$mergedNodes = New-Object System.Collections.Generic.List[pscustomobject]
$seenIds = New-Object System.Collections.Generic.HashSet[string]
foreach ($n in $liveNodes) { if (-not $seenIds.Contains($n.id)) { $null = $mergedNodes.Add($n); $null = $seenIds.Add($n.id) } }
foreach ($n in $newNodes) { if (-not $seenIds.Contains($n.id)) { $null = $mergedNodes.Add($n); $null = $seenIds.Add($n.id) } }

$mergedEdges = New-Object System.Collections.Generic.List[pscustomobject]
$seenEdges = New-Object System.Collections.Generic.HashSet[string]
foreach ($e in $liveEdges) {
    $k = "$($e.from)|$($e.to)|$($e.relation)"
    if (-not $seenEdges.Contains($k)) { $null = $mergedEdges.Add($e); $null = $seenEdges.Add($k) }
}
foreach ($e in $newEdges) {
    $k = "$($e.from)|$($e.to)|$($e.relation)"
    if (-not $seenEdges.Contains($k)) { $null = $mergedEdges.Add($e); $null = $seenEdges.Add($k) }
}

# --- resolve inheritance edges to real node ids -------------------------------
$shortNameIndex = @{}
foreach ($n in $mergedNodes) {
    if ($n.type -in @('class', 'interface', 'struct', 'enum', 'record')) {
        if (-not $shortNameIndex.ContainsKey($n.name)) { $shortNameIndex[$n.name] = $n.id }
    }
}
function Resolve-TypeId($kind, $name) {
    $candidates = @($mergedNodes | Where-Object { $_.type -eq $kind -and $_.name -eq $name })
    if ($candidates.Count -eq 1) { return $candidates[0].id }
    if ($shortNameIndex.ContainsKey($name)) { return $shortNameIndex[$name] }
    return "type:${kind}:.${name}"
}
$resolvedEdges = New-Object System.Collections.Generic.List[pscustomobject]
foreach ($e in $mergedEdges) {
    $target = $e.to
    if ($target -match '^type:(?<kind>interface|class|struct|enum|record):\.(?<name>.+)$') {
        $r = Resolve-TypeId $matches['kind'] $matches['name']
        if ($r) { $target = $r }
    }
    $null = $resolvedEdges.Add([pscustomobject]@{ from = $e.from; to = $target; relation = $e.relation })
}
$mergedEdges = $resolvedEdges

$graph = [ordered]@{
    version = 1
    generated = (Get-Date).ToString('s')
    root = $Root
    fileCount = $allFiles.Count
    changedCount = $changed.Count
    deletedCount = $deleted.Count
    mode = $Mode
    nodes = $mergedNodes
    edges = $mergedEdges
}
$json = $graph | ConvertTo-Json -Depth 10
$utf8 = New-Object System.Text.UTF8Encoding($false)
[System.IO.File]::WriteAllText($GraphPath, $json, $utf8)

$stateObj = [ordered]@{ generated = (Get-Date).ToString('s'); mode = $Mode; files = $current }
$stateJson = $stateObj | ConvertTo-Json -Depth 5
[System.IO.File]::WriteAllText($StatePath, $stateJson, $utf8)

Write-Output ("graph updated: {0} nodes, {1} edges, {2} files changed, {3} files deleted, mode={4}" -f $mergedNodes.Count, $mergedEdges.Count, $changed.Count, $deleted.Count, $Mode)
