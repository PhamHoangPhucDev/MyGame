# Tap-target arrow (Resources/UI/Interact/IC_TargetArrow.png): 9x6 downward triangle,
# dark blue outline #0054E1, cyan fill #00DFFF - matches the user's reference (2026-12-15).
param([string]$out)
Add-Type -AssemblyName System.Drawing
$rows = @("ooooooooo","offfffffo",".offfffo.","..offfo..","...ofo...","....o....")
$bmp = New-Object System.Drawing.Bitmap 9, 6, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$c = @{ 'o' = [System.Drawing.Color]::FromArgb(255,0x00,0x54,0xE1); 'f' = [System.Drawing.Color]::FromArgb(255,0x00,0xDF,0xFF) }
for ($y=0; $y -lt 6; $y++) { for ($x=0; $x -lt 9; $x++) { $ch = [string]$rows[$y][$x]; if ($c.ContainsKey($ch)) { $bmp.SetPixel($x,$y,$c[$ch]) } else { $bmp.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(0,0,0,0)) } } }
$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
