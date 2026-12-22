param(
    [Parameter(Mandatory = $true, HelpMessage = "Örn: v1.0.0 veya 1.0.0")]
    [string]$Version
)

$ErrorActionPreference = "Stop"

# Sürüm numarasını 'v' öneki ile standartlaştır
if (-not $Version.StartsWith("v")) {
    $Version = "v$Version"
}

$notesFile = Join-Path $PSScriptRoot "SURUM_NOTLARI.md"
if (-not (Test-Path $notesFile)) {
    Write-Error "SURUM_NOTLARI.md dosyası bulunamadı!"
    exit 1
}

# Git deposu kontrolü
if (-not (Test-Path (Join-Path $PSScriptRoot ".git"))) {
    Write-Error "Bu klasör henüz bir Git deposu değil. Önce 'git init' ve GitHub 'origin' bağlantısını yapın."
    exit 1
}

# Değişiklik varsa commit et
$status = git status --porcelain
if ($status) {
    Write-Host "Değişiklikler commit ediliyor..." -ForegroundColor Cyan
    git add .
    git commit -m "Release $Version"
}

# Etiket (tag) oluştur ve GitHub'a gönder
Write-Host "Tag oluşturuluyor: $Version" -ForegroundColor Cyan
git tag -a $Version -m "Sürüm $Version"

$branch = (git rev-parse --abbrev-ref HEAD).Trim()
Write-Host "GitHub'a gönderiliyor ($branch ve $Version)..." -ForegroundColor Cyan
git push origin $branch
git push origin $Version

# GitHub CLI ile Releases kısmında yayınla
if (Get-Command gh -ErrorAction SilentlyContinue) {
    Write-Host "GitHub Release yayınlanıyor: $Version" -ForegroundColor Green
    gh release create $Version --title "Sürüm $Version" --notes-file $notesFile
    Write-Host "Tamamlandı! $Version sürümü GitHub Releases kısmında yayınlandı." -ForegroundColor Green
} else {
    Write-Warning "GitHub CLI (gh) yüklü değil. Kod ve tag GitHub'a gönderildi."
    Write-Warning "Release'i otomatik yayınlamak için 'winget install GitHub.cli' ile gh kurup 'gh auth login' yapın."
}
