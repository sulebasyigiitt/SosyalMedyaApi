using Microsoft.AspNetCore.Mvc;
using SosyalMedyaApi.Models;
using SosyalMedyaApi.Services;

namespace SosyalMedyaApi.Controllers
{
    [ApiController]
    [Route("/gonderiler")]
    public class GonderiController : ControllerBase
    {
        private IGonderiService _gonderiService;
        public GonderiController(IGonderiService gonderiService)
        {
            _gonderiService = gonderiService;
        }

        [HttpGet]
        public async Task<List<Gonderi>> Hepsi([FromQuery] int sayfaNo = 1, [FromQuery] int sayfaBoyutu = 10)
        {
            return await _gonderiService.Hepsi(sayfaNo, sayfaBoyutu);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> IdyeGore(int id)
        {
            var gonderi = await _gonderiService.IdyeGore(id);
            if (gonderi == null)
                return NotFound();
            return Ok(gonderi);

        }

        [HttpPost]
        public async Task<IActionResult> Ekle(Gonderi gonderi)
        {
            var eklendi = await _gonderiService.Ekle(gonderi);
            return CreatedAtAction(nameof(IdyeGore), new { id = eklendi.Id }, eklendi);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Guncelle(int id, Gonderi yeniGonderi)
        {
            var guncellenmis = await _gonderiService.Guncelle(id, yeniGonderi);
            if (guncellenmis == null)
                return NotFound();
            return Ok(guncellenmis);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Sil(int id)
        {
            var silindi = await _gonderiService.Sil(id);
            if (!silindi)
                return NotFound();
            return Ok("Gonderi silindi!");
        }

        [HttpPost("{id}/begen")]
        public async Task<IActionResult> Begen(int id)
        {
            var gonderi = await _gonderiService.Begen(id);
            if (gonderi == null)
                return NotFound();
            return Ok(gonderi);

        }

        [HttpGet("kullanici/{kullaniciAdi}")]
        public async Task<List<Gonderi>> KullaniciyaGore(string kullaniciAdi, [FromQuery] int sayfaNo = 1, [FromQuery] int sayfaBoyutu = 10)
        {
            return await _gonderiService.KullaniciyaGore(kullaniciAdi, sayfaNo, sayfaBoyutu);
        }

        [HttpGet("ara/{kelime}")]
        public async Task<List<Gonderi>> Ara(string kelime, [FromQuery] int sayfaNo = 1, [FromQuery] int sayfaBoyutu = 10)
        {
            return await _gonderiService.Ara(kelime, sayfaNo, sayfaBoyutu);
        }
    }
}
