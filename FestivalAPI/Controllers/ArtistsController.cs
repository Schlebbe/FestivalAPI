using FestivalAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace FestivalAPI.Controllers
{
    [Route("api")]
    [ApiController]
    public class ArtistsController : Controller
    {
        private static List<Artist> _Artists = new List<Artist>()
        {
            new Artist { Id = 1, Name = "AC/DC", Genre = "Rock", Description = "Världens bästa rockband" },
            new Artist { Id = 2, Name = "Zara Larsson", Genre = "Pop", Description = "En bubblig världsartist som gillar att dansa" },
            new Artist { Id = 3, Name = "Ken Ring", Genre = "Hiphop", Description = "Hässelbys stolthet (enligt Jonna)" }
        };

        [HttpGet]
        [Route("artists")]
        public async Task<ActionResult<List<Artist>>> GetArtists()
        { 
            return await Task.FromResult(Ok(_Artists)); 
        }

        [HttpGet]
        [Route("artists/{id}")]
        public async Task<ActionResult<Artist>> GetArtist(int id)
        {
            var artist = _Artists.FirstOrDefault(a => a.Id == id);

            if (artist == null)
            {
                return NotFound();
            }

            return await Task.FromResult(Ok(artist));
        }

        [HttpPost]
        [Route("artists")]
        public async Task<ActionResult<Artist>> AddArtist([FromBody] Artist artist)
        {
            var newId = _Artists.Max(a => a.Id) + 1;
            artist.Id = newId;
            _Artists.Add(artist);

            return await Task.FromResult(Created("api/artists", artist));
        }

        [HttpPatch]
        [Route("artists")]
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
        [Route("artists/{id}")]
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
