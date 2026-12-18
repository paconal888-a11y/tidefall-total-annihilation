[CmdletBinding()]
param(
    [ValidateSet("sectors", "base")][string]$Mode = "sectors",
    [string]$LogPath,
    [string]$Peer,
    [string]$OutputPath
)
$ErrorActionPreference = "Stop"

# 최신 경기에서 시스템이 기록한 숫자만 읽는다. 원본 로그와 사용자 설정은 수정하지 않는다.
if (-not $LogPath) {
    $LogPath = Join-Path $env:LOCALAPPDATA "Tidefall\Release20Public\$Mode\TA Reborn\logs\game.log"
}
if (-not (Test-Path -LiteralPath $LogPath -PathType Leaf)) {
    throw "게임 기록을 찾지 못했습니다. 실행기에서 고른 구성과 일치하는지 확인하거나 -LogPath로 파일을 지정하세요."
}
$header = ""
$role = ""
$samples = [ordered]@{}
foreach ($line in (Get-Content -LiteralPath $LogPath -Encoding UTF8)) {
    if ($line -match '^\[[^\]]+ INFO\s+ta_reborn::app\] Tidefall network protocol=([a-f0-9]{8}) teams=(\[[\d, ]+\]) computers=(\d+)$') {
        $header = "TF-LAN-1 $($Matches[1]) $($Matches[2]) $($Matches[3])"
        $role = ""
        $samples = [ordered]@{}
    }
    if ($header -and $line -match '^\[[^\]]+ INFO\s+ta_reborn::game\] net: tick (\d+) backlog \d+ host (true|false) checksum ([a-f0-9]{16}) desync (\S+)$') {
        $tick, $hostFlag, $value, $sync = $Matches[1], $Matches[2], $Matches[3], $Matches[4]
        if ($sync -ne "None") { throw "동기화 오류가 감지됐습니다. 해당 시점은 $tick 틱입니다." }
        $currentRole = if ($hostFlag -eq "true") { "HOST" } else { "GUEST" }
        if ($role -and $currentRole -ne $role) { throw "세션 역할이 바뀌었습니다. 같은 경기의 기록인지 확인하세요." }
        $role = $currentRole
        if ($samples.Contains($tick) -and $samples[$tick] -ne $value) { throw "한 기록 안에서 $tick 틱의 상태가 다릅니다." }
        $samples[$tick] = $value
    }
}
if (-not $header -or $samples.Count -lt 3) {
    throw "검증할 기록이 모자랍니다. 전투를 30초 이상 진행한 뒤 다시 실행하세요."
}
$report = @($header, $role) + @(foreach ($tick in $samples.Keys) { "$tick $($samples[$tick])" })
if ($OutputPath) {
    # 사용자가 직접 지정한 새 결과 파일 한 개에만 저장한다.
    $dest = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputPath)
    $file = [System.IO.File]::Open($dest, [System.IO.FileMode]::CreateNew, [System.IO.FileAccess]::Write)
    try {
        $bytes = [System.Text.Encoding]::ASCII.GetBytes(([string]::Join([Environment]::NewLine, $report)) + [Environment]::NewLine)
        $file.Write($bytes, 0, $bytes.Length)
    } finally { $file.Dispose() }
    Write-Output "검증용 파일을 저장했습니다. 역할 $role, 기록 $($samples.Count)개"
} elseif (-not $Peer) {
    $report
}
if ($Peer) {
    $rows = @(Get-Content -LiteralPath $Peer -Encoding UTF8)
    if ($rows.Count -lt 5 -or $rows[0] -ne $header) { throw "버전, 팀 구성 또는 컴퓨터 수가 다르거나 검증용 파일이 아닙니다." }
    if ($rows[1] -notin @("HOST", "GUEST") -or $rows[1] -eq $role) { throw "호스트와 참가자 양쪽 파일이 하나씩 필요합니다." }
    $other = @{}
    for ($i=2; $i -lt $rows.Count; $i++) {
        if ($rows[$i] -notmatch '^(\d+) ([a-f0-9]{16})$') { throw "다른 PC의 검증용 파일 형식을 확인하세요." }
        $tick, $value = $Matches[1], $Matches[2]
        if ($other.ContainsKey($tick)) { throw "중복된 기록이 있습니다." }
        $other[$tick] = $value
    }
    $overlap = @($samples.Keys | Where-Object { $other.ContainsKey($_) })
    if ($overlap.Count -lt 3) { throw "두 PC에 공통으로 남은 시점이 3개 미만입니다." }
    foreach ($tick in $overlap) {
        if ($samples[$tick] -ne $other[$tick]) { throw "두 PC의 상태가 $tick 틱에서 다릅니다. 같은 경기인지 확인하세요." }
    }
    Write-Output "공통 시점 $($overlap.Count)개에서 상태가 모두 일치했습니다. 이 PC 기록 $($samples.Count)개, 다른 PC 기록 $($other.Count)개"
}
