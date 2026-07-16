using SosyalMedyaApi.Models;

namespace SosyalMedyaApi.Services
{
    public interface IGonderiService
    {
        Task<List<Gonderi>> Hepsi(int sayfaNo, int sayfaBoyutu);
        Task<Gonderi?> IdyeGore(int id);
        Task<Gonderi> Ekle(Gonderi gonderi);
        Task<Gonderi?> Guncelle(int id, Gonderi yeniGonderi);
        Task<bool> Sil(int id);
        Task<Gonderi?> Begen(int id);
        Task<List<Gonderi>> KullaniciyaGore(string kullaniciAdi, int sayfaNo, int sayfaBoyutu);
        Task<List<Gonderi>> Ara(string kelime, int sayfaNo, int sayfaBoyutu);
    }
}
