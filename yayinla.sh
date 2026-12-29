#!/bin/zsh

# GitHub Releases'e otomatik sürüm yayınlama scripti
set -e

NOT_DOSYASI="/Users/fc07/Desktop/csharp_oyun/Sürüm Notları.md"

if [[ ! -f "$NOT_DOSYASI" ]]; then
  echo "Hata: 'Sürüm Notları.md' dosyası bulunamadı!"
  exit 1
fi

echo -n "Sürüm numarasını girin (örn: v1.0.0): "
read SURUM

if [[ -z "$SURUM" ]]; then
  echo "Hata: Sürüm numarası boş olamaz."
  exit 1
fi

# Sürüm Notları.md içindeki en son "## " başlığının altındaki notları al
GECICI_NOT=$(mktemp)
awk '
  /^## / {
    if (bulundu) exit
    bulundu=1
  }
  bulundu { print }
' "$NOT_DOSYASI" > "$GECICI_NOT"

if [[ ! -s "$GECICI_NOT" ]]; then
  cp "$NOT_DOSYASI" "$GECICI_NOT"
fi

echo "GitHub Releases'e '$SURUM' sürümü yayınlanıyor..."
gh release create "$SURUM" --title "$SURUM" --notes-file "$GECICI_NOT"

rm -f "$GECICI_NOT"
echo "Başarılı! '$SURUM' sürümü GitHub Releases'e yayınlandı."
