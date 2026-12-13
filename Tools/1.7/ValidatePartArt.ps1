# 在 Windows PowerShell 或 PowerShell 7 上从任意目录运行。仅检查文件，不启动游戏。
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Add-Type -AssemblyName System.Drawing
$mod = (Resolve-Path "$PSScriptRoot/../..").Path
$textures = Join-Path $mod 'Cont/Textures'
$source = Join-Path $mod 'Source/1.7/LCAbnormalities'

function Get-PartImageSize([string]$Path) {
    $png = [System.Drawing.Bitmap]::FromFile($Path)
    try {
        if ($png.RawFormat.Guid -ne [System.Drawing.Imaging.ImageFormat]::Png.Guid -or
            $png.PixelFormat -ne [System.Drawing.Imaging.PixelFormat]::Format32bppArgb) {
            throw "贴图必须为 RGBA PNG  $Path"
        }
        return $png.Size
    } finally {
        $png.Dispose()
    }
}

# 贴图坐标为原画布左上角起算的半开区间。每一行必须能由程序集中的加载器读取。
$table = Join-Path $source 'Shared/PartRegions.tsv'
$project = [xml](Get-Content -LiteralPath "$source/LCAbnormalities.csproj" -Raw -Encoding UTF8)
if (!$project.SelectSingleNode("//EmbeddedResource[@LogicalName='LCAbnormalities.PartRegions.tsv' and @Include='Shared\PartRegions.tsv']")) {
    throw '项目缺少 PartRegions.tsv 嵌入资源'
}
$lines = Get-Content -LiteralPath $table -Encoding UTF8
if ($lines[0] -cne "path`twidth`theight`tleft`ttop`tright`tbottom") { throw 'PartRegions.tsv 表头不匹配' }
$regions = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
foreach ($line in $lines | Select-Object -Skip 1) {
    $row = $line.Split("`t")
    if ($row.Count -ne 7 -or $row[0] -cnotmatch '^Things/(Pawn|Building)/.+/(Parts|Attachments)/.+$') {
        throw "无法解析部件记录  $line"
    }
    $key = $row[0]
    $width, $height, $x, $y, $right, $bottom = [int[]]$row[1..6]
    if ($x -lt 0 -or $y -lt 0 -or $right -le $x -or $bottom -le $y -or $right -gt $width -or $bottom -gt $height) {
        throw "部件区域超出原画布  $line"
    }
    $size = Get-PartImageSize "$textures/$key.png"
    if ([Math]::Max($size.Width, $size.Height) -gt 512) { throw "单件超过 512  $key" }
    # 导出时短边按 4 像素取整。
    $scale = [Math]::Max($size.Width, $size.Height) / [Math]::Max(($right - $x), ($bottom - $y))
    if ([Math]::Abs($size.Width - ($right - $x) * $scale) -gt 2.01 -or
        [Math]::Abs($size.Height - ($bottom - $y) * $scale) -gt 2.01) {
        throw "部件宽高比和裁剪区域不一致  $key"
    }
    $regions.Add($key, ($row[1..6] -join ',') + "/$($size.Width)x$($size.Height)")
}

# 同一方向下更换材质时复用网格，替换帧的裁剪位置和贴图尺寸必须一致。
$used = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
$groups = 0
foreach ($file in Get-ChildItem -LiteralPath "$mod/1.7/Defs/PawnRenderTreeDefs" -Filter '*.xml') {
    $defs = [xml](Get-Content -LiteralPath $file.FullName -Raw -Encoding UTF8)
    foreach ($node in $defs.SelectNodes('//li')) {
        $sides = @{}
        foreach ($field in $node.ChildNodes) {
            if ($field.Name -notmatch 'texPath') { continue }
            $side = $field.Name.EndsWith('Left')
            foreach ($leaf in $field.SelectNodes('.//text()')) {
                $key = $leaf.Value.Trim()
                if ($key -notmatch '/(Parts|Attachments)/') { continue }
                if (!$regions.ContainsKey($key)) { throw "缺少裁剪记录  $key  $($file.Name)" }
                if ($sides.ContainsKey($side) -and $sides[$side] -cne $regions[$key]) {
                    throw "同方向的替换帧区域不相符  $key  $($file.Name)"
                }
                $sides[$side] = $regions[$key]
                [void]$used.Add($key)
            }
        }
        $groups += $sides.Count
    }
}
foreach ($key in $regions.Keys) {
    if (!$used.Contains($key)) { throw "渲染树没有使用部件  $key" }
}

# 精灵盛宴沿用 Spine 3.6 的图集格式。旋转区域按实际占用的宽高检查。
$spine = Join-Path $mod 'Cont/Spine/FairyFestival'
$atlas = (Get-Content -LiteralPath "$spine/Fairy.atlas.txt" -Raw -Encoding UTF8).Trim()
$names = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
foreach ($block in ($atlas -split '\r?\n\s*\r?\n')) {
    $rows = $block -split '\r?\n'
    $size = Get-PartImageSize "$textures/Things/Pawn/FairyFestival/Spine/$($rows[0])"
    if ($rows[1] -ne "size: $($size.Width),$($size.Height)" -or ($rows.Length - 5) % 7 -ne 0) {
        throw "图集尺寸或格式不匹配  $($rows[0])"
    }
    $rects = [Collections.Generic.List[System.Drawing.Rectangle]]::new()
    for ($i = 5; $i -lt $rows.Length; $i += 7) {
        $name = $rows[$i]
        if (!$names.Add($name)) { throw "图集包含重名区域  $name" }
        if ($rows[$i+1] -notmatch '^\s*rotate: (true|false)$') { throw "旋转标记无法识别  $name" }
        $rotated = $Matches[1] -eq 'true'
        $x, $y = [int[]](($rows[$i+2] -replace '^\s*xy: ', '') -split ',')
        $width, $height = [int[]](($rows[$i+3] -replace '^\s*size: ', '') -split ',')
        if ($rotated) { $width, $height = $height, $width }
        $rect = [Drawing.Rectangle]::new($x, $y, $width, $height)
        if ($width -le 0 -or $height -le 0 -or [Math]::Max($width, $height) -gt 512 -or
            $x -lt 0 -or $y -lt 0 -or $rect.Right -gt $size.Width -or $rect.Bottom -gt $size.Height) {
            throw "图集区域越界或尺寸错误  $name"
        }
        foreach ($other in $rects) {
            if ($rect.IntersectsWith($other)) { throw "图集区域重叠  $name" }
        }
        $rects.Add($rect)
    }
}
$skeleton = Get-Content -LiteralPath "$spine/Fairy.json" -Raw -Encoding UTF8 | ConvertFrom-Json
foreach ($slot in $skeleton.skins.default.PSObject.Properties) {
    foreach ($attachment in $slot.Value.PSObject.Properties) {
        if (!$names.Contains($attachment.Name)) { throw "骨架缺少对应的图集区域  $($attachment.Name)" }
    }
}
Write-Output "通过检查。$($regions.Count) 个裁剪部件，$groups 组方向与替换帧，$($names.Count) 个 Spine 区域。"
