# Snaps an AI-made "pixel art" portrait to its real pixel grid and clears the flat background.
# Usage: PixelSnapPortrait.ps1 -src in.png -out out.png [-size 24] [-preview preview.png]
param([string]$src, [string]$out, [int]$size = 24, [string]$preview = "", [int]$bgTol = 40)
Add-Type -AssemblyName System.Drawing
$b = [System.Drawing.Bitmap]::FromFile($src)
$W = $b.Width; $H = $b.Height
$bg = $b.GetPixel(2, 2)
function IsBg($c) { return ([math]::Abs($c.R - $bg.R) + [math]::Abs($c.G - $bg.G) + [math]::Abs($c.B - $bg.B)) -le $bgTol -or $c.A -lt 128 }
# Bounding box of the figure.
$minX = $W; $minY = $H; $maxX = -1; $maxY = -1
for ($y = 0; $y -lt $H; $y++) { for ($x = 0; $x -lt $W; $x++) { if (-not (IsBg $b.GetPixel($x, $y))) { if ($x -lt $minX) { $minX = $x }; if ($x -gt $maxX) { $maxX = $x }; if ($y -lt $minY) { $minY = $y }; if ($y -gt $maxY) { $maxY = $y } } } }
# Source pixel cell = most common run length of equal colours inside the box (runs >= 2).
$runs = @{}
for ($y = $minY; $y -le $maxY; $y += 3) {
  $run = 1
  for ($x = $minX + 1; $x -le $maxX; $x++) {
    $a = $b.GetPixel($x, $y); $p = $b.GetPixel($x - 1, $y)
    if (([math]::Abs($a.R - $p.R) + [math]::Abs($a.G - $p.G) + [math]::Abs($a.B - $p.B)) -lt 24) { $run++ } else { if ($run -ge 2) { $runs[$run] = 1 + [int]$runs[$run] }; $run = 1 }
  }
}
$cell = ($runs.GetEnumerator() | Sort-Object Value -Descending | Select-Object -First 1).Key
if (-not $cell) { $cell = [math]::Max(1, [math]::Round(($maxX - $minX + 1) / $size)) }
$cols = [math]::Round(($maxX - $minX + 1) / $cell); $rows = [math]::Round(($maxY - $minY + 1) / $cell)
$o = New-Object System.Drawing.Bitmap $size, $size
$ox = [math]::Floor(($size - $cols) / 2); $oy = $size - $rows
for ($r = 0; $r -lt $rows; $r++) { for ($c = 0; $c -lt $cols; $c++) {
  $sx = [math]::Min($W - 1, [int]($minX + ($c + 0.5) * $cell)); $sy = [math]::Min($H - 1, [int]($minY + ($r + 0.5) * $cell))
  $px = $b.GetPixel($sx, $sy); $tx = $ox + $c; $ty = $oy + $r
  if ($tx -lt 0 -or $ty -lt 0 -or $tx -ge $size -or $ty -ge $size) { continue }
  if (-not (IsBg $px)) { $o.SetPixel($tx, $ty, [System.Drawing.Color]::FromArgb(255, $px.R, $px.G, $px.B)) }
} }
$o.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
"cell=$cell grid=${cols}x$rows box=$minX,$minY-$maxX,$maxY"
if ($preview) {
  $p = New-Object System.Drawing.Bitmap ($size * 10), ($size * 10)
  $g = [System.Drawing.Graphics]::FromImage($p); $g.InterpolationMode = 'NearestNeighbor'; $g.PixelOffsetMode = 'Half'
  $g.Clear([System.Drawing.Color]::FromArgb(255, 30, 60, 90)); $g.DrawImage($o, 0, 0, $size * 10, $size * 10); $p.Save($preview); $g.Dispose(); $p.Dispose()
}
$o.Dispose(); $b.Dispose()
