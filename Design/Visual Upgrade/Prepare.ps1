param([Parameter(Mandatory)][string]$Packages,[Parameter(Mandatory)][string]$Destination)
$ErrorActionPreference='Stop'
$out=[IO.Path]::GetFullPath($Destination)
Add-Type -AssemblyName System.Drawing
Push-Location -LiteralPath $Packages
try{
    foreach($kit in @('city-kit-industrial','city-kit-commercial','city-kit-roads','car-kit','watercraft-kit')){
        $path=Join-Path $kit 'Models/OBJ format/Textures'
        $image=[System.Drawing.Bitmap]::new((Resolve-Path -LiteralPath "$path/colormap.png").Path)
        $buf=[IO.BinaryWriter]::new([IO.File]::Open((Join-Path (Resolve-Path -LiteralPath $path).Path 'pixels.bin'),[IO.FileMode]::Create))
        try{
            $buf.Write([int]$image.Width)
            $buf.Write([int]$image.Height)
            for($y=0;$y -lt $image.Height;$y++){
                for($x=0;$x -lt $image.Width;$x++){$buf.Write([int]$image.GetPixel($x,$y).ToArgb())}
            }
        }finally{$buf.Dispose();$image.Dispose()}
    }
    & node "$PSScriptRoot/Bake.cjs" $out
    if($LASTEXITCODE){throw 'Model conversion failed'}
}finally{Pop-Location}
