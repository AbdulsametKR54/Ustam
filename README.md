# Ustam

Ustam, müşteriler ile çeşitli alanlardaki ustaları buluşturan, randevu ve puanlama sistemine sahip modern bir servis platformudur. Proje ASP.NET Core Web API backend, Entity Framework Core ile MSSQL veritabanı ve Blazor WebAssembly frontend teknolojileri kullanılarak geliştirilmiştir.

## Özellikler

- **Kullanıcı Kayıt ve Giriş:** Müşteri ve usta olarak kayıt olma, roller bazlı yetkilendirme.
- **Usta Başvuru:** Usta olmak isteyen kullanıcıların başvuru yapması ve admin onay süreci.
- **Randevu Takvimi:** Onaylı taleplerin takvim üzerinde yönetimi.
- **Puanlama ve Yorum:** Müşteriler ustaları temizlik, davranış ve fiyat kriterlerine göre puanlayabilir, yorum bırakabilir.
- **Bildirim Sistemi:** Kullanıcıların sistem olaylarından anlık haberdar edilmesi.
- **Admin Paneli:** Kullanıcı, usta, başvuru ve istatistik yönetimi.
- **İstatistikler:** Toplam kullanıcı, aktif/pasif kullanıcı sayısı, toplam usta, bekleyen başvuru, toplam talep ve ortalama puan gibi genel bilgiler.

## Teknolojiler

- Backend: ASP.NET Core Web API
- Veri Erişim: Entity Framework Core, MSSQL
- Frontend: Blazor WebAssembly
- Authentication: JWT & Role-based Authorization
- Versiyon Kontrol: Git & GitHub

## Katmanlı Mimari

Projede iş mantığı, veri erişim ve API katmanları ayrı tutulmuş; sürdürülebilir ve test edilebilir yapı sağlanmıştır. DTO'lar ile istemciye veri aktarımı optimize edilmiştir.

## Kurulum ve Çalıştırma

1. **Veritabanı:** MSSQL Server üzerinde projeye ait veritabanını oluşturun. `appsettings.json` içindeki bağlantı stringini kendi ortamınıza göre düzenleyin.
2. **Migration:** `dotnet ef database update` komutu ile veri tabanı tablolarını oluşturun.
3. **Backend:** `Ustam.API` projesini çalıştırın.
4. **Frontend:** `Ustam.UI` projesini çalıştırarak Blazor WebAssembly istemcisini başlatın.
5. **API Endpoint:** `https://localhost:{port}/api` adresinden API'yi kullanabilirsiniz.

## Proje Yapısı

- `Ustam.API`: Backend Web API projesi
- `Ustam.Application`: DTO ve servis arayüzleri
- `Ustam.Domain`: Entity sınıfları ve domain modeller
- `Ustam.Infrastructure`: Veri erişim ve servis implementasyonları
- `Ustam.UI`: Blazor WebAssembly tabanlı frontend

## Lisans

Bu proje MIT Lisansı ile lisanslanmıştır. Daha fazla bilgi için LICENSE dosyasına bakabilirsiniz.

---

**Ustam** ile ustaları kolayca bulun, randevularınızı kolayca yönetin, güvenilir puanlarla doğru tercih yapın!  
Proje geliştirilmekte olup, katkı ve önerilere açıktır.

---

**İletişim:**  
Abdulsamet KIR – [GitHub Profil](https://github.com/AbdulsametKR54)  
Email: abdulsametkr1300@gmail.com  
