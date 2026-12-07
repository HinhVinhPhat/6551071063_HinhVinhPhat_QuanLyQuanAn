# ============================================================
#  build-release.ps1
#  Đóng gói Quản Lý Quán Ăn thành file .exe self-contained
#  và nén thành file .zip để nộp bài.
#
#  Cách dùng:
#    powershell -ExecutionPolicy Bypass -File scripts/build-release.ps1
#
#  Kết quả:
#    publish/win-x64/QuanLyQuanAn.exe
#    dist/6551071063_HinhVinhPhat_QuanLyQuanAn_v1.0.0.zip
# ============================================================

[CmdletBinding()]
param(
    [string]$Configuration = "Release",
    [string]$Runtime       = "win-x64",
    [string]$Version       = "1.0.0"
)

$ErrorActionPreference = "Stop"

# --- Đường dẫn ---
$ScriptDir  = Split-Path -Parent $MyInvocation.MyCommand.Path
$RootDir    = Split-Path -Parent $ScriptDir
$Project    = Join-Path $RootDir "QuanLyQuanAn\QuanLyQuanAn.csproj"
$PublishDir = Join-Path $RootDir "publish\$Runtime"
$DistDir    = Join-Path $RootDir "dist"
$ZipName    = "6551071063_HinhVinhPhat_QuanLyQuanAn_v$Version.zip"
$ZipPath    = Join-Path $DistDir $ZipName

Write-Host "==============================================" -ForegroundColor Cyan
Write-Host "  Đóng gói Quản Lý Quán Ăn v$Version"          -ForegroundColor Cyan
Write-Host "==============================================" -ForegroundColor Cyan
Write-Host "Project : $Project"
Write-Host "Publish : $PublishDir"
Write-Host "Zip     : $ZipPath"
Write-Host ""

if (-not (Test-Path $Project)) {
    throw "Không tìm thấy project: $Project"
}

# --- Kiểm tra dotnet ---
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw "Không tìm thấy 'dotnet'. Hãy cài .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0"
}

# --- Dọn thư mục cũ ---
if (Test-Path $PublishDir) { Remove-Item $PublishDir -Recurse -Force }
if (-not (Test-Path $DistDir)) { New-Item -ItemType Directory -Path $DistDir -Force | Out-Null }

# --- Publish self-contained single-file ---
Write-Host "[1/3] Đang publish self-contained single-file..." -ForegroundColor Yellow

dotnet publish $Project `
    -c $Configuration `
    -r $Runtime `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -p:DebugType=None `
    -p:DebugSymbols=false `
    -p:Version=$Version `
    -o $PublishDir

if ($LASTEXITCODE -ne 0) {
    throw "Publish thất bại (exit code $LASTEXITCODE)."
}

$ExePath = Join-Path $PublishDir "QuanLyQuanAn.exe"
if (-not (Test-Path $ExePath)) {
    throw "Không thấy file exe sau khi publish: $ExePath"
}

Write-Host "      OK: $ExePath" -ForegroundColor Green

# --- Chép tài liệu đi kèm ---
Write-Host "[2/3] Chép tài liệu (README, docs)..." -ForegroundColor Yellow

$PublishDocs = Join-Path $PublishDir "docs"
if (-not (Test-Path $PublishDocs)) { New-Item -ItemType Directory -Path $PublishDocs -Force | Out-Null }

$readme = Join-Path $RootDir "README.md"
if (Test-Path $readme) { Copy-Item $readme (Join-Path $PublishDir "README.md") -Force }

$docsDir = Join-Path $RootDir "docs"
if (Test-Path $docsDir) {
    Copy-Item (Join-Path $docsDir "*.md") $PublishDocs -Force -ErrorAction SilentlyContinue
    $shots = Join-Path $docsDir "screenshots"
    if (Test-Path $shots) {
        Copy-Item $shots (Join-Path $PublishDocs "screenshots") -Recurse -Force
    }
}

# File hướng dẫn chạy nhanh
$huongDan = @"
QUẢN LÝ QUÁN ĂN – Hình Vĩnh Phát (6551071063)
==============================================

1. Giải nén toàn bộ file zip ra một thư mục.
2. Chạy: QuanLyQuanAn.exe
3. Không cần cài .NET (bản self-contained).

Dữ liệu được lưu tại:
   %APPDATA%\QuanLyQuanAn\data.json

Muốn xóa dữ liệu và tạo lại dữ liệu mẫu:
   - Đóng ứng dụng
   - Xóa file data.json ở đường dẫn trên
   - Mở lại ứng dụng

Lưu ý: Windows SmartScreen có thể cảnh báo vì file exe
chưa ký số. Chọn "More info" -> "Run anyway".
"@
$huongDan | Set-Content -Path (Join-Path $PublishDir "HUONG_DAN_CHAY.txt") -Encoding UTF8

# --- Nén zip ---
Write-Host "[3/3] Đang nén file zip..." -ForegroundColor Yellow

if (Test-Path $ZipPath) { Remove-Item $ZipPath -Force }
Compress-Archive -Path (Join-Path $PublishDir "*") -DestinationPath $ZipPath -CompressionLevel Optimal

$zipInfo = Get-Item $ZipPath
$sizeMb  = [math]::Round($zipInfo.Length / 1MB, 2)

Write-Host ""
Write-Host "==============================================" -ForegroundColor Green
Write-Host "  HOÀN TẤT"                                     -ForegroundColor Green
Write-Host "==============================================" -ForegroundColor Green
Write-Host "EXE : $ExePath"
Write-Host "ZIP : $ZipPath"
Write-Host "Size: $sizeMb MB"
Write-Host ""
Write-Host "Bước tiếp theo:" -ForegroundColor Cyan
Write-Host "  - Tải file zip lên GitHub Releases / Google Drive."
Write-Host "  - Dán link tải vào README và bài nộp."
