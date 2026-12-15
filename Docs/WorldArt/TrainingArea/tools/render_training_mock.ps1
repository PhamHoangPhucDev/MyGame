param([string]$Root)
Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'
$pfc = New-Object System.Drawing.Text.PrivateFontCollection
$pfc.AddFontFile((Join-Path $Root 'Assets\Resources\Fonts\PressStart2P-Regular.ttf'))
$fam = $pfc.Families[0]
$F8 = New-Object System.Drawing.Font($fam, 8, [System.Drawing.GraphicsUnit]::Pixel)
$F16 = New-Object System.Drawing.Font($fam, 16, [System.Drawing.GraphicsUnit]::Pixel)
$fmt = [System.Drawing.StringFormat]::GenericTypographic
function C([string]$h) { [System.Drawing.ColorTranslator]::FromHtml($h) }
$SLATE = C '#1C1F26'; $ROW = C '#252A33'; $BRD = C '#4A5260'
$PLUM = C '#4A3140'; $CARD = C '#6A4048'; $PBRD = C '#B89AA0'
$GOLD = C '#F2D84A'; $GOLDA = C '#F2D030'; $GREEN = C '#7ED67E'; $GREENF = C '#1F4A2E'
$CYAN = C '#5ED0E0'; $WHITE = C '#F4F4F0'; $MUTE = C '#8A8F9A'; $OUT = C '#141018'
$HP = C '#C8303C'; $HPD = C '#8A1E28'; $TRACK = C '#1A1A22'; $TAG = C '#FF4FA0'

$script:g = $null
function Box($x, $y, $w, $h, $fill, $border) {
  $b = New-Object System.Drawing.SolidBrush($fill); $script:g.FillRectangle($b, $x, $y, $w, $h); $b.Dispose()
  if ($border) { $p = New-Object System.Drawing.SolidBrush($border)
    $script:g.FillRectangle($p, $x, $y, $w, 1); $script:g.FillRectangle($p, $x, $y + $h - 1, $w, 1)
    $script:g.FillRectangle($p, $x, $y, 1, $h); $script:g.FillRectangle($p, $x + $w - 1, $y, 1, $h); $p.Dispose() }
}
function Txt($s, $x, $y, $col, $font = $F8, [switch]$NoOutline) {
  if (-not $NoOutline) { $o = New-Object System.Drawing.SolidBrush($OUT)
    foreach ($d in @(@(-1,0),@(1,0),@(0,-1),@(0,1),@(1,1))) { $script:g.DrawString($s, $font, $o, $x + $d[0], $y + $d[1], $fmt) }; $o.Dispose() }
  $b = New-Object System.Drawing.SolidBrush($col); $script:g.DrawString($s, $font, $b, $x, $y, $fmt); $b.Dispose()
}
function W($s, $px = 8) { $s.Length * $px }
function TxtR($s, $right, $y, $col) { Txt $s ($right - (W $s)) $y $col }
function TxtC($s, $cx, $y, $col, $font = $F8, $px = 8) { Txt $s ([int]($cx - (W $s $px) / 2)) $y $col $font }
function Btn($label, $x, $y, $w, $h, $kind) {
  if ($kind -eq 'play') { Box $x $y $w $h $GREENF $GREEN; $tc = $GREEN }
  elseif ($kind -eq 'plum') { Box $x $y $w $h $PLUM $PBRD; $tc = $WHITE }
  else { Box $x $y $w $h $ROW $BRD; $tc = $WHITE }
  TxtC $label ($x + $w / 2) ($y + [int](($h - 8) / 2)) $tc
}
function Tag($n, $x, $y) {
  $b = New-Object System.Drawing.SolidBrush($TAG); $script:g.FillRectangle($b, $x, $y, 11, 11); $b.Dispose()
  Txt "$n" ($x + 2) ($y + 2) $WHITE -NoOutline
}
function Arrow($x, $y, $col) { $b = New-Object System.Drawing.SolidBrush($col)
  for ($i = 0; $i -lt 4; $i++) { $script:g.FillRectangle($b, $x + $i, $y + 3 - $i, 1, 1 + 2 * $i) }; $b.Dispose() }

function DamagePanel($x, $y, $w, $btnH, [switch]$Pc) {
  $h = 90 + $btnH; if ($Pc) { $h += 11 }
  Box $x $y $w $h $SLATE $BRD
  Txt 'DAMAGE TEST' ($x + 6) ($y + 5) $WHITE
  Txt 'X' ($x + $w - 13) ($y + 5) $MUTE
  Box ($x + 1) ($y + 16) ($w - 2) 1 $CYAN $null
  # live dot + label
  Box ($x + [int]($w / 2) - 18) ($y + 23) 4 4 $GREEN $null
  TxtC 'LIVE' ($x + $w / 2 + 3) ($y + 21) $GREEN
  Txt 'DPS' ($x + 10) ($y + 37) $GOLD
  Txt '554.9' ($x + $w - 10 - 80) ($y + 33) $GOLD $F16
  Txt 'DMG' ($x + 8) ($y + 54) $MUTE; Txt '2623' ($x + 40) ($y + 54) $WHITE
  TxtR '4.7S' ($x + $w - 8) ($y + 54) $WHITE; TxtR 'TIME ' ($x + $w - 8 - 32) ($y + 54) $MUTE
  Txt 'HITS' ($x + 8) ($y + 64) $MUTE; Txt '49' ($x + 48) ($y + 64) $WHITE
  TxtR '86' ($x + $w - 8) ($y + 64) $GOLD; TxtR 'MAX ' ($x + $w - 8 - 16) ($y + 64) $MUTE
  # dummy hp bar
  Box ($x + 8) ($y + 75) ($w - 16) 5 $TRACK $null
  Box ($x + 8) ($y + 75) ([int](($w - 16) * 0.62)) 4 $HP $null
  Box ($x + 8) ($y + 79) ([int](($w - 16) * 0.62)) 1 $HPD $null
  $bw = [int](($w - 16 - 8) / 3); $by = $y + 84
  Btn 'RESET' ($x + 8) $by $bw $btnH 'n'
  Btn 'PAUSE' ($x + 12 + $bw) $by $bw $btnH 'n'
  Btn 'PLAY' ($x + 16 + 2 * $bw) $by $bw $btnH 'play'
  if ($Pc) { Txt 'F9' ($x + 8) ($by + $btnH + 4) $GOLD; Txt 'RESET' ($x + 28) ($by + $btnH + 4) $MUTE; Txt 'F10' ($x + 80) ($by + $btnH + 4) $GOLD; Txt 'HIEN/AN' ($x + 108) ($by + $btnH + 4) $MUTE }
}
function StatusPlate($x, $y, $w) {
  Box $x $y $w 36 $SLATE $BRD
  Txt 'QUAI' ($x + 6) ($y + 5) $MUTE; Txt '3/3' ($x + 46) ($y + 5) $WHITE; Txt 'HOI 6S' ($x + 82) ($y + 5) $CYAN
  Txt 'EXP PHIEN' ($x + 6) ($y + 15) $MUTE; Txt '+24' ($x + 86) ($y + 15) $GREEN
  Txt 'LV 8' ($x + 6) ($y + 25) $GOLD
  Box ($x + 46) ($y + 27) ($w - 52) 4 (C '#2A3A44') $null
  Box ($x + 46) ($y + 27) ([int](($w - 52) * 0.4)) 4 (C '#BFE6EE') $null
}
function ClassStrip($x, $y, $size, $step, [switch]$Horizontal, [switch]$Keys, [switch]$Label) {
  $names = 'A','B','L','S','V'
  if ($Label) { Txt 'CLASS' $x ($y - 11) $MUTE }
  for ($i = 0; $i -lt 5; $i++) {
    $cx = if ($Horizontal) { $x + $i * $step } else { $x }
    $cy = if ($Horizontal) { $y } else { $y + $i * $step }
    Box $cx $cy $size $size $CARD $PBRD
    if ($i -eq 0) { Box ($cx - 1) ($cy - 1) ($size + 2) ($size + 2) $GOLDA $null; Box ($cx + 1) ($cy + 1) ($size - 2) ($size - 2) $CARD $null }
    TxtC $names[$i] ($cx + $size / 2) ($cy + [int](($size - 8) / 2)) ($(if ($i -eq 0) { $GOLD } else { $WHITE }))
    if ($Keys) { Txt ("F" + ($i + 1)) ($cx + $size + 3) ($cy + [int](($size - 8) / 2)) $MUTE }
  }
}
function ExitBtn($x, $y, $w, $h) {
  Box $x $y $w $h $PLUM $PBRD; Arrow ($x + 6) ($y + [int]($h / 2) - 3) $WHITE; Txt 'VE LANG' ($x + 14) ($y + [int](($h - 8) / 2)) $WHITE
}
function Joystick($cx, $cy, $r) {
  $p = New-Object System.Drawing.Pen((C '#5A5E6A'), 2); $script:g.DrawEllipse($p, $cx - $r, $cy - $r, 2 * $r, 2 * $r); $p.Dispose()
  $b = New-Object System.Drawing.SolidBrush((C '#808490')); $script:g.FillEllipse($b, $cx - 9, $cy - 9, 18, 18); $b.Dispose()
}
function Render($bgPath, $kw, $kh, $scale, $outPath, [scriptblock]$draw, $caption) {
  $bmp = New-Object System.Drawing.Bitmap($kw, $kh)
  $script:g = [System.Drawing.Graphics]::FromImage($bmp)
  $script:g.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::SingleBitPerPixelGridFit
  $script:g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
  $bg = [System.Drawing.Image]::FromFile($bgPath); $script:g.DrawImage($bg, 0, 0, $kw, $kh); $bg.Dispose()
  $script:g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::None
  $b = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(70, 0, 0, 0)); $script:g.FillRectangle($b, 0, 0, $kw, $kh); $b.Dispose()
  & $draw
  Box 0 ($kh - 11) $kw 11 ([System.Drawing.Color]::FromArgb(220, 20, 16, 24)) $null
  Txt $caption 3 ($kh - 10) $TAG -NoOutline
  $script:g.Dispose()
  $big = New-Object System.Drawing.Bitmap(($kw * $scale), ($kh * $scale))
  $g2 = [System.Drawing.Graphics]::FromImage($big)
  $g2.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
  $g2.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
  $g2.DrawImage($bmp, 0, 0, $kw * $scale, $kh * $scale); $g2.Dispose()
  $big.Save($outPath, [System.Drawing.Imaging.ImageFormat]::Png); $big.Dispose(); $bmp.Dispose()
}

$dir = Join-Path $Root 'Docs\WorldArt\TrainingArea'
$bgL = Join-Path $dir 'current\TRAINING_NOW_16x9.png'
$bgP = Join-Path $dir 'current\TRAINING_NOW_9x16.png'

# PC 16:9 (kit 640x360, Px 3)
Render $bgL 640 360 3 (Join-Path $dir 'TRAINING_MOCK_PC_16x9.png') {
  StatusPlate 232 32 176; Tag 1 409 32
  DamagePanel 438 96 196 14 -Pc; Tag 2 424 96
  ClassStrip 8 70 22 26 -Keys -Label; Tag 3 52 58
  ExitBtn 556 52 78 16; Tag 4 543 52
  Txt 'x49 HITS' 548 214 $WHITE; Tag 5 535 213
} 'MOCKUP PC 16:9  KIT 640x360 PX3'

# Mobile 16:9 (touch: bigger tap targets, no key hints)
Render $bgL 640 360 3 (Join-Path $dir 'TRAINING_MOCK_MOBILE_16x9.png') {
  StatusPlate 232 32 176; Tag 1 409 32
  DamagePanel 430 84 204 20; Tag 2 416 84
  ClassStrip 8 70 26 30 -Label; Tag 3 50 58
  ExitBtn 552 52 82 20; Tag 4 539 52
  Txt 'x49 HITS' 548 216 $WHITE; Tag 5 535 215
  Joystick 60 296 34; Txt '(SAN CO)' 28 336 $MUTE
} 'MOCKUP MOBILE 16:9  KIT 640x360 PX3  NUT CHAM >=20PX'

# Mobile 9:16 (kit 288x512, Px 2)
Render $bgP 288 512 4 (Join-Path $dir 'TRAINING_MOCK_MOBILE_9x16.png') {
  StatusPlate 56 98 160; Tag 1 42 98
  DamagePanel 6 258 276 20; Tag 2 6 245
  ClassStrip 258 100 24 28; Tag 3 244 100
  ExitBtn 200 74 82 18; Tag 4 187 74
  Txt 'x49 HITS' 180 200 $WHITE; Tag 5 167 199
} 'MOCKUP 9:16 - KIT 288x512 PX2'
'done'
