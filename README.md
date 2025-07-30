# Internship and Job Application Portal

Internship Job Application Portal, staj ve iş başvurularını kolaylaştırmak için tasarlanmış kapsamlı bir web uygulamasıdır. Temel özellikleri şunlardır:
Kullanıcılar başvuru ekranından bilgilerini doldurarak formu iletirler
İletilen form admin kullanıcıya mail olarak PDF'e dönüştürülüp iletilir.


### Notlar
- Veri tabanı olarak PostgreSQL kullanılmıştır.
- PDF oluşturmak için QuestPDF kütüphanesi kullanılmıştır.

## Özellikler
[x] Staj ve iş başvuru formları

[x] PDF'e dönüştürülmüş başvuru formlarının admin'e e-posta ile iletilmesi

[x] Çok adımlı form desteği

[X] reCAPTCHA Entegrasyonu

## Gereksinimler
- .Net 9 SDK
- Angular (15.x+)
- PostgreSQL
- SMTP sunucusu (örn:Gmail SMTP)
- Google reCAPTCHA v2 Site Key & Secret Key

## Kurulum

### Frontend

### Backend
1. Projeyi klonlayın:

```bash
git clone https://github.com/Octapull/internship-job-application-portal.git
cd internship-job-application-portal/src/api
```

2. appsettings.example.json dosyasını appsettings.json olarak kopyalayın ve gerekli ayarları yapın.

```bash
cp appsettings.example.json appsettings.json
```

3. appsettings.json dosyasındaki alanları kendi ortam bilgilerinize göre düzenleyin (reCAPTCHA anahtarları, PostgreSQL connection string, SMTP ayarları vb.).

4. Veritabanını oluşturun.

```bash
dotnet ef database update
```

## Kullanım
Uygulamayı başlattıktan sonra, ana ekranda staj veya iş başvuru formunu seçin.
Gerekli bilgileri doldurun ve formu gönderin.
Başvurunuz başarıyla iletildiğinde, admin kullanıcıya PDF olarak e-posta gönderilecektir.

## Proje Hiyerarşisi

```md
internship-job-application-portal/
│
├── src/
│   ├── services/         # API veya iş mantığı
│   ├── pages/            # Sayfa bileşenleri
│   └── utils/            # Yardımcı fonksiyonlar
│
├── tests/                # Test dosyaları
├── public/               # Statik dosyalar
├── .env.example          # Örnek ortam değişkenleri
└── README.md
```

## Contributing
Fork the repository

Create a feature branch
git checkout -b feature/amazing-feature

Make your changes

Add tests for new functionality

Commit your changes
git commit -m 'Add amazing feature'

Push to the branch
git push origin feature/amazing-feature

Open a Pull Request
