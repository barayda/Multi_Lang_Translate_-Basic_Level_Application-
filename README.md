# Multi_Lang_Translate_-Basic_Level_Application-

Bu proje, C# ile geliştirilmiş çok dilli çeviri uygulamasıdır.
Uygulama Google Cloud Translation API kullanır ve kullanıcıların metinleri farklı dillere çevirmesine olanak tanır.

🟢 API anahtarı kodda görünmez!
Google API anahtarı Windows Ortam Değişkeni (Environment Variable) üzerinden okunur.

🚀 Özellikler : 
 Google Cloud Translation API v2 ile çeviri
 Kaynak dil ve hedef dil seçimi
 Çok satırlı giriş ve çıkış alanı
 API anahtarı kodda bulunmaz → Güvenli
 WinForms arayüz
 Hata yönetimi ve durum mesajları

 🔧 Kullanılan Teknolojiler : 
.NET 6 / .NET 7 / .NET 8 WinForms
C#
Google Cloud Translation API
HttpClient
Json Serialization (System.Text.Json)

🔐 API Anahtarını Gizleme (Environment Variable) : 

Bu projede API anahtarı kesinlikle kod içinde tutulmaz.
Windows’a şu ortam değişkenini ekle:
Değişken adı:
GOOGLE_TRANSLATE_API_KEY

Değişken değeri:
Google Cloud Translation API anahtarın
Kontrol etmek için CMD aç:
echo %GOOGLE_TRANSLATE_API_KEY%
Eğer API anahtarı görünüyorsa → işlem başarılıdır.

🌍 Desteklenen Diller : 
Türkçe (tr)
İngilizce (en)
Almanca (de)
Fransızca (fr)
İspanyolca (es)
İtalyanca (it)
Portekizce (pt)
Rusça (ru)
Arapça (ar)
Çince (zh-CN)

▶️ Projeyi Çalıştırma : 
1️⃣ Depoyu bilgisayarına klonla  :  git clone <repo-link>
2️⃣ Google Cloud Translation API key oluştur  :  https://console.cloud.google.com/
3️⃣ API key’i Windows ortam değişkenine ekle  :  GOOGLE_TRANSLATE_API_KEY
4️⃣ Visual Studio'yu yeniden aç
5️⃣ Projeyi çalıştır → Metni yaz → Dilleri seç → ÇEVİR butonuna bas

🛑 Hata Alırsan ;
❗ “API anahtarı bulunamadı!”
Visual Studio'yu admin olarak çalıştırma
Ortam değişkenini “User variables” kısmına eklediğinden emin ol
Bilgisayarı yeniden başlat
❗ “StatusCode 400 / 403”
API anahtarın yanlış olabilir
Cloud Translation API etkinleştirilmemiş olabilir
