# MİT — Proje Planı

Unreal proje adı: `MIT`  
Tür: İstihbarat ve casusluk temalı kurgu  
Şablon: Araştırma / Hikâye Başlangıç  
Kamera: Üçüncü şahıs  
Mekân: Türkiye / İstanbul  
Dil: ses tr, altyazı tr, en

## Kullanıcının oyun açıklaması

Türkiye'de geçen üçüncü şahıs polisiye macera.

## Projeye kaynak kodu eklenen sistemler

- **Çekirdek: karakter, kamera, GameMode, HUD, kayıt/yükleme** (uygulandı) — Üçüncü/birinci şahıs kamera, Enhanced Input (çalışma anında oluşturulur, .uasset gerekmez), F5/F9 hızlı kayıt.
- **Etkileşim sistemi** (uygulandı) — Kameradan iz düşümü, E / gamepad X ile etkileşim, IForgeInteractable arayüzü, toplanabilir eşya aktörü.
- **Envanter sistemi** (uygulandı) — Yığınlanan eşyalar, slot sınırı, değişim olayı, kayıt dosyasına yazılır.
- **Görev sistemi** (uygulandı) — GameInstance alt sistemi: başlat / ilerlet / tamamla / başarısız, kayıt dosyasına yazılır.
- **Diyalog ve altyazı** (uygulandı) — DataTable (CSV) veya satır içi replikler, HUD altyazısı, replikten görev başlatma.
- **Basit NPC ve AI Controller** (uygulandı) — NavMesh üzerinde rastgele dolaşma; etkileşim modülü varsa konuşulabilir NPC.
- **Sağlık ve hasar** (uygulandı) — Replike edilen sağlık, Unreal hasar olaylarına bağlı, ölüm olayı.

## Henüz üretilmeyen / yapılacak gereksinimler

_(yok)_

## Önemli

- Karakter, şehir, araç modelleri ve sesler otomatik üretilmez; Dosya Aktarma ile eklenmelidir.
- Harita `Content/Maps/Main.umap` Editor otomasyonuyla oluşturulur; oluşturulana kadar oyun paketlenemez.
