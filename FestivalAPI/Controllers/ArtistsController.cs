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
    }
}

