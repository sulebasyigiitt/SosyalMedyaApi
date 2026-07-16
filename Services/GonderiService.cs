using SosyalMedyaApi.Data;
using SosyalMedyaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace SosyalMedyaApi.Services
{
    public class GonderiService : IGonderiService
    {
        private AppDbContext _db;
        public GonderiService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Gonderi>> Hepsi(int sayfaNo, int sayfaBoyutu)
        {
            return await _db.Gonderiler
                .Skip((sayfaNo - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .ToListAsync();
        }
        public async Task<Gonderi?> IdyeGore(int id)
        {
            return await _db.Gonderiler.FindAsync(id);
        }
        public async Task<Gonderi> Ekle(Gonderi gonderi)
        {
            await _db.Gonderiler.AddAsync(gonderi);
            await _db.SaveChangesAsync();
            return gonderi;
        }

        public async Task<Gonderi?> Guncelle(int id, Gonderi yeniGonderi)
        {
            var mevcut = await _db.Gonderiler.FindAsync(id);
            if (mevcut == null)
                return null;
            mevcut.KullaniciAdi = yeniGonderi.KullaniciAdi;
            mevcut.Icerik = yeniGonderi.Icerik;
            mevcut.Tarih = yeniGonderi.Tarih;
            mevcut.BegeniSayisi = yeniGonderi.BegeniSayisi;

            await _db.SaveChangesAsync();
            return mevcut;
        }

        public async Task<bool> Sil(int id)
        {
            var gonderi = await _db.Gonderiler.FindAsync(id);
            if (gonderi == null)
                return false;

            _db.Gonderiler.Remove(gonderi);
            await _db.SaveChangesAsync();
            return true;
        }
        public async Task<Gonderi?> Begen(int id)
        {
            var gonderi = await _db.Gonderiler.FindAsync(id);
            if (gonderi == null)
                return null;

            gonderi.BegeniSayisi++;
            await _db.SaveChangesAsync();
            return gonderi;
        }
        public async Task<List<Gonderi>> KullaniciyaGore(string kullaniciAdi, int sayfaNo, int sayfaBoyutu)
        {
            return await _db.Gonderiler
                .Where(g => g.KullaniciAdi.ToLower() == kullaniciAdi.ToLower())
                .Skip((sayfaNo - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .ToListAsync();
        }

        public async Task<List<Gonderi>> Ara(string kelime, int sayfaNo, int sayfaBoyutu)
        {
            return await _db.Gonderiler
                .Where(g => g.Icerik.ToLower().Contains(kelime.ToLower()))
                .Skip((sayfaNo - 1) * sayfaBoyutu)
                .Take(sayfaBoyutu)
                .ToListAsync();
        }
    }
}
