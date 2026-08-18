using FestivalAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace FestivalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtistsController : Controller
    {
        public static List<Artist> _Artists = new List<Artist>()
        {
            new Artist { Id = 1, Name = "AC/DC", Genre = "Rock", Description = "Världens bästa rockband" },
            new Artist { Id = 2, Name = "Zara Larsson", Genre = "Pop", Description = "En bubblig världsartist som gillar att dansa" },
            new Artist { Id = 3, Name = "Ken Ring", Genre = "Hiphop", Description = "Hässelbys stolthet (enligt Jonna)" }
        };

        [HttpGet]
        public async Task<ActionResult<List<Artist>>> GetArtists()
        { 
            return await Task.FromResult(Ok(_Artists)); 
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<Artist>> GetArtist(int id)
        {
            var artist = _Artists.FirstOrDefault(a => a.Id == id);

            if (artist == null)
            {
                return NotFound();
            }

            return await Task.FromResult(Ok(artist));
        }

        [HttpGet]
        [Route("search")]
        public async Task<ActionResult<Artist>> GetArtistByName([FromQuery] string name)
        {
            var artists = _Artists.Where(a => a.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
            if (artists == null || artists.Count == 0)
            {
                return NotFound();
            }

            return await Task.FromResult(Ok(artists));
        }

        [HttpGet]
        [Route("performances")]
        public async Task<ActionResult<List<Performance>>> GetPerformancesByArtist(int artistId)
        {
            var performances = PerformanceController._Performances.Where(p => p.Artist.Id == artistId).ToList();
            if (performances.Count == 0)
            {
                return NotFound();
            }

            return await Task.FromResult(Ok(performances));
        }

        [HttpPost]
        public async Task<ActionResult<Artist>> AddArtist([FromBody] Artist artist)
        {
            var newId = _Artists.Max(a => a.Id) + 1;
            artist.Id = newId;
            _Artists.Add(artist);

            return await Task.FromResult(Created("api/artists", artist));
        }

        [HttpPatch]
        public async Task<ActionResult<Artist>> UpdateArtist([FromBody] Artist artist)
        {
            var existingArtist = _Artists.FirstOrDefault(a => a.Id == artist.Id);

            if (existingArtist == null)
            {
                return NotFound();
            }

            _Artists.Remove(existingArtist);
            _Artists.Add(artist);

            return await Task.FromResult(Ok(artist));
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ActionResult<Artist>> DeleteArtist(int id)
        {
            var artist = _Artists.FirstOrDefault(a => a.Id == id);

            if (artist == null)
            {
                return NotFound();
            }

            _Artists.Remove(artist);

            return await Task.FromResult(Ok());
        }
    }
}
