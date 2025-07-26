# Internship and Job Application Portal

Internship Job Application Portal, staj ve iş başvurularını kolaylaştırmak için tasarlanmış kapsamlı bir web uygulamasıdır. Temel özellikleri şunlardır:
Kullanıcılar başvuru ekranından bilgilerini doldurarak formu iletirler
İletilen form admin kullanıcıya mail olarak PDF'e dönüştürülüp iletilir.


### Notlar
- Veri tabanı kullanılması durumunda Postgresql kullanılacaktır

## Özellikler
[x] Staj ve iş başvuru formları

[x] PDF'e dönüştürülmüş başvuru formlarının admin'e e-posta ile iletilmesi

[x] Çok adımlı form desteği

[X] Recaptcha Entegrasyonu

## Gereksinimler
- Node.js (önerilen: >= 16.x)
- Angular (önerilen: >= 15.x)
- PostgreSQL
- SMTP destekli bir e-posta servisi
- Recaptcha Site Key

## Kurulum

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
