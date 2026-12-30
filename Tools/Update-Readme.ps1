$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$readme=Join-Path $root 'README.md'
$register=Get-Content (Join-Path $root 'REQUIREMENTS_TRACEABILITY.md') -Encoding UTF8
$sections=[ordered]@{}
$seen=@{}
$labels=@{'Implemented and verified'='Verified';'Partially implemented'='Partial';'Blocked'='Blocked';'Implemented but unverified'='Unverified';'Missing'='Missing'}
foreach($line in $register){
 if($line -match '^## (\d+)\. (.+)$'){
  $section=$Matches[1]
  $sections[$section]=@{title=$Matches[2];rows=@()}
 }elseif($line -match '^\| (\d+\.\d+) \|'){
  $id=$Matches[1]
  $cells=$line.Split('|')
  $status=$labels[$cells[4].Trim()]
  if(!$status -or $cells.Count -ne 9 -or $seen.ContainsKey($id) -or !$id.StartsWith("$section.")){throw "Invalid requirement $id"}
  $seen[$id]=$status
  $sections[$section].rows+="| $id | $($cells[2].Trim()) | $status |"
 }
}
if($seen.Count -ne 857 -or $sections.Count -ne 34){throw 'Unexpected master register size'}
$marker='<!-- MASTER-STATUS -->'
$raw=Get-Content $readme -Raw -Encoding UTF8
$intro=($raw -split $marker)[0].TrimEnd()
$lines=@(
 $intro
 ''
 $marker
 '## Master prompt status'
 ''
 'This list includes every numbered audit entry, including headings, examples and repeated instructions. Counts describe audit rows. They do not measure the percentage of the game finished.'
 ''
 '| Status | Rows | Meaning |'
 '|---|---:|---|'
 "| Verified | $(@($seen.Values -eq 'Verified').Count) | Passed the checks described in the register. |"
 "| Partial | $(@($seen.Values -eq 'Partial').Count) | Some work or verification remains. |"
 "| Blocked | $(@($seen.Values -eq 'Blocked').Count) | Requires device access or character review. |"
 ''
 '[Evidence, source files and limitations for each row](REQUIREMENTS_TRACEABILITY.md) · [Build and run](#build-and-run)'
 ''
 'Expand any section below. Run `pwsh -File Tools/Update-Readme.ps1` after editing the register.'
 ''
 foreach($number in $sections.Keys){
  $s=$sections[$number]
  $title=[System.Net.WebUtility]::HtmlEncode($s.title)
  $v=@($s.rows -like '*| Verified |').Count
  '<details>'
  "<summary><strong>$number. $title</strong> ($v of $($s.rows.Count) verified)</summary>"
  ''
  '| ID | Master prompt requirement | Status |'
  '|---|---|---|'
  $s.rows
  ''
  '</details>'
  ''
 }
)
[IO.File]::WriteAllText($readme,($lines -join "`n"),[Text.UTF8Encoding]::new($false))
