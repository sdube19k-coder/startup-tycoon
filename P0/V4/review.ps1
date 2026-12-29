Add-Type -AssemblyName System.Drawing
$root=(Get-Location).Path
foreach($n in 'Sushil','Shyamlal'){
$sheet=[Drawing.Bitmap]::new(1206,1166)
$g=[Drawing.Graphics]::FromImage($sheet)
$g.Clear([Drawing.Color]::FromArgb(14,25,47))
$g.InterpolationMode='HighQualityBicubic'
$g.TextRenderingHint='AntiAliasGridFit'
function Put-Frame($file,$x,$y,$w,$h,$a,$b,$c,$d){
$im=[Drawing.Image]::FromFile("$root/$file.png")
$g.DrawImage($im,[Drawing.Rectangle]::new($x,$y,$w,$h),$a,$b,$c,$d,[Drawing.GraphicsUnit]::Pixel)
$im.Dispose()
}
$font=[Drawing.Font]::new('Segoe UI',15,[Drawing.FontStyle]::Bold)
$g.DrawString("$n   /   REFERENCE",$font,[Drawing.Brushes]::Gold,18,13)
$g.DrawString('PREVIOUS    /    V3',$font,[Drawing.Brushes]::White,418,13)
if($n -eq 'Sushil'){
Put-Frame '../../SourceArt/ref3' 16 58 386 386 1218 310 81 81
Put-Frame '../../SourceArt/ref3' 30 454 344 696 1226 6 128 259
}else{
Put-Frame '../../SourceArt/ref0' 16 58 386 386 1176 890 99 99
Put-Frame '../../SourceArt/ref0' 30 454 344 696 1157 610 133 269
}
$g.DrawString('UPDATED    /    V4',$font,[Drawing.Brushes]::Gold,812,13)
Put-Frame "../V3/$n-face" 410 58 386 386 0 0 560 560
Put-Frame "../V3/$n-body" 429 454 348 696 0 0 480 960
Put-Frame "$n-face" 804 58 386 386 0 0 560 560
Put-Frame "$n-body" 823 454 348 696 0 0 480 960
$sheet.Save("$root/$n-review.png",[Drawing.Imaging.ImageFormat]::Png)
$g.Dispose();$sheet.Dispose()
}






