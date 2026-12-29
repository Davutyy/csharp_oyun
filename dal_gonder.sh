#!/bin/zsh

# Her güncelleme için otomatik sıfırdan yeni bir dal (branch) oluşturup GitHub'a gönderme scripti
set -e

DAL_ADI="guncelleme-$(date +%Y%m%d-%H%M%S)"
COMMIT_MESAJI="${1:-Güncelleme: $DAL_ADI}"

echo "Yeni dal oluşturuluyor: $DAL_ADI"
git checkout -b "$DAL_ADI"

git add .
git commit -m "$COMMIT_MESAJI" || echo "Commitlenecek yeni değişiklik yok."
git push -u origin "$DAL_ADI"

echo "Başarılı! Değişiklikler sıfırdan oluşturulan '$DAL_ADI' dalı ile GitHub'a gönderildi."
