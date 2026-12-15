param([string]$out)
Add-Type -AssemblyName System.Drawing
$rows = @("..ooooo..","..ohffo..","..offfo..","ooofffooo",".ohffffo.","..offfo..","...ofo...","....o....")
$bmp = New-Object System.Drawing.Bitmap 9, 8, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$c = @{ 'o' = [System.Drawing.Color]::FromArgb(255,0x1B,0x4F,0x8A); 'f' = [System.Drawing.Color]::FromArgb(255,0x3F,0xA9,0xF5); 'h' = [System.Drawing.Color]::FromArgb(255,0x9E,0xD8,0xFF) }
for ($y=0; $y -lt 8; $y++) { for ($x=0; $x -lt 9; $x++) { $ch = $rows[$y][$x]; if ($c.ContainsKey([string]$ch)) { $bmp.SetPixel($x,$y,$c[[string]$ch]) } else { $bmp.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(0,0,0,0)) } } }
$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
