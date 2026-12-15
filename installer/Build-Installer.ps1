$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

$installerDir = $PSScriptRoot
$coffeeRoot = Split-Path -Parent $installerDir
$releaseDir = Join-Path $coffeeRoot 'dist'
$payloadDir = Join-Path $installerDir 'payload'
$prereqDir = Join-Path $installerDir 'prerequisites'
$files = @(
    '咖啡有记.exe',
    '咖啡有记.exe.config',
    'CoffeeBrew.Core.dll',
    'CoffeeBrew.Data.dll',
    'Microsoft.Web.WebView2.Core.dll',
    'Microsoft.Web.WebView2.WinForms.dll',
    'System.Data.SQLite.dll',
    'WebView2Loader.dll',
    'Logo.png',
    'coffee-brew.db',
    'coffee-brew-en.db'
)
$folders = @('Audio', 'Db', 'Help', 'Help-EN', 'Help-I18N', 'Lang', 'x64')

foreach ($required in $files) {
    $source = Join-Path $releaseDir $required
    if (!(Test-Path -LiteralPath $source -PathType Leaf)) { throw "缺少运行文件：$source" }
}
foreach ($required in $folders) {
    $source = Join-Path $releaseDir $required
    if (!(Test-Path -LiteralPath $source -PathType Container)) { throw "缺少运行目录：$source" }
}
foreach ($required in @('NDP48-x86-x64-AllOS-ENU.exe', 'MicrosoftEdgeWebView2RuntimeInstallerX64.exe')) {
    $source = Join-Path $prereqDir $required
    if (!(Test-Path -LiteralPath $source -PathType Leaf)) { throw "缺少离线依赖安装程序：$source" }
    $signature = Get-AuthenticodeSignature -FilePath $source
    if ($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notmatch 'Microsoft Corporation') {
        throw "依赖安装程序签名无效：$source"
    }
}

New-Item -ItemType Directory -Force -Path $payloadDir | Out-Null
Get-ChildItem -LiteralPath $payloadDir -Force | ForEach-Object {
    if ($_.PSIsContainer) { Remove-Item -LiteralPath $_.FullName -Recurse -Force }
    else { Remove-Item -LiteralPath $_.FullName -Force }
}
foreach ($name in $files) {
    Copy-Item -LiteralPath (Join-Path $releaseDir $name) -Destination $payloadDir -Force
}
foreach ($name in $folders) {
    Copy-Item -LiteralPath (Join-Path $releaseDir $name) -Destination $payloadDir -Recurse -Force
}

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $csc)) { throw '未找到 Windows .NET Framework 编译器。' }
$iconGenerator = Join-Path $installerDir 'CreateCoffeeIcon.exe'
& $csc /nologo /target:exe /r:System.Drawing.dll "/out:$iconGenerator" (Join-Path $installerDir 'CreateCoffeeIcon.cs')
if ($LASTEXITCODE -ne 0) { throw '咖啡豆图标工具编译失败。' }
$iconPath = Join-Path $installerDir 'CoffeeBrewDesk.ico'
$previewPath = Join-Path $installerDir 'CoffeeBrewDesk-icon-preview.png'
& $iconGenerator $iconPath $previewPath
if ($LASTEXITCODE -ne 0) { throw '桌面快捷方式图标生成失败。' }
Copy-Item -LiteralPath $iconPath -Destination $payloadDir -Force

foreach ($forbidden in @('Backups', 'CoffeeBrewDesk.exe.WebView2', '咖啡有记.exe.WebView2', 'Audio\Audio')) {
    if (Test-Path -LiteralPath (Join-Path $payloadDir $forbidden)) { throw "发布载荷意外包含缓存或冗余目录：$forbidden" }
}

$compiler = Join-Path $installerDir 'InnoSetup\ISCC.exe'
if (!(Test-Path -LiteralPath $compiler)) {
    throw "未找到 Inno Setup 编译器：$compiler。先安装 installer\InnoSetup-7.1.0-x64.exe。"
}
Push-Location $installerDir
try {
    & $compiler '/Qp' 'CoffeeBrewDesk.iss'
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup 编译失败，退出代码：$LASTEXITCODE" }
}
finally {
    Pop-Location
}

$setup = Join-Path $releaseDir '咖啡有记安装程序-1.2.0.exe'
if (!(Test-Path -LiteralPath $setup -PathType Leaf)) { throw '安装程序没有生成。' }
$setupInfo = Get-Item -LiteralPath $setup
$hash = Get-FileHash -LiteralPath $setup -Algorithm SHA256
Write-Output "安装程序：$setup"
Write-Output ('大小：{0:N1} MB' -f ($setupInfo.Length / 1MB))
Write-Output "SHA-256：$($hash.Hash)"
