# 📱 Sosyal Medya API

Kullanıcıların gönderi paylaşabildiği, beğenebildiği ve arayabildiği basit bir sosyal medya REST API'si. ASP.NET Core ile geliştirilmiştir.

## ✨ Özellikler

- **Gönderi CRUD** — gönderi ekleme, listeleme, güncelleme, silme
- **Feed (Akış)** — gönderileri sayfalama ile listeleme
- **Beğeni** — gönderileri beğenme (beğeni sayısı artırma)
- **Arama** — içeriğe göre gönderi arama
- **Filtreleme** — kullanıcıya göre gönderileri listeleme
- **Validation** — içerik zorunlu ve en fazla 280 karakter

## 🛠️ Kullanılan Teknolojiler

- ASP.NET Core (Web API)
- Entity Framework Core
- MariaDB (Docker)
- Service Pattern (katmanlı mimari)

## 🚀 Nasıl Çalıştırılır

1. Depoyu klonlayın:
   git clone https://github.com/sulebasyigiitt/SosyalMedyaApi.git
2. MariaDB'nin çalıştığından emin olun (Docker) ve `Program.cs`'teki connection string'i kendi ayarlarınıza göre düzenleyin.
3. Veritabanını oluşturun:
   dotnet ef database update
4. Projeyi çalıştırın:
   dotnet run
5. API dokümantasyonuna erişin: `/scalar/v1`

## 📌 API Endpoint'leri

| Metot | Endpoint | Açıklama |
|-------|----------|----------|
| GET | `/gonderiler` | Tüm gönderiler (feed, sayfalı) |
| GET | `/gonderiler/{id}` | Tek gönderi |
| POST | `/gonderiler` | Yeni gönderi |
| PUT | `/gonderiler/{id}` | Gönderi güncelle |
| DELETE | `/gonderiler/{id}` | Gönderi sil |
| POST | `/gonderiler/{id}/begen` | Gönderi beğen |
| GET | `/gonderiler/ara/{kelime}` | İçerikte arama |
| GET | `/gonderiler/kullanici/{kullaniciAdi}` | Kullanıcının gönderileri |
