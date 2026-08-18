using FestivalAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace FestivalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceController : Controller
    {
        public static List<Performance> _Performances = new List<Performance>()
        {
           new Performance { Id = 1, Artist = ArtistsController._Artists.FirstOrDefault(a => a.Id == 1), Stage = StageController._Stages.FirstOrDefault(s => s.Id == 1), Date = DateTime.Now , EndTime = DateTime.Now.AddMinutes(360), StartTime = DateTime.Now },
           new Performance { Id = 2, Artist = ArtistsController._Artists.FirstOrDefault(a => a.Id == 2), Stage = StageController._Stages.FirstOrDefault(s => s.Id == 2), Date = DateTime.Now.AddDays(-10) , EndTime = DateTime.Now.AddDays(-10).AddMinutes(860), StartTime = DateTime.Now.AddDays(-10) },
        };

        [HttpGet]
        public async Task<ActionResult<List<Performance>>> GetPerformances()
        {
            return await Task.FromResult(Ok(_Performances));
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<Performance>> GetPerformance(int id)
        {
            var performance = _Performances.FirstOrDefault(s => s.Id == id);

            if (performance == null)
            {
                return NotFound();
            }

            return await Task.FromResult(Ok(performance));
        }

        [HttpGet]
        [Route("date")]
        public async Task<ActionResult<List<Performance>>> GetPerformancesByDate([FromQuery] DateTime date)
        {
            var performances = _Performances.Where(p => p.Date.Date > date.Date).ToList();
            if (performances.Count == 0)
            {
                return NotFound();
            }

            return await Task.FromResult(Ok(performances));
        }

        [HttpGet]
        [Route("stage")]
        public async Task<ActionResult<List<Performance>>> GetPerformancesByStage([FromQuery] int stageId)
        {
            var performances = _Performances.Where(p => p.Stage.Id == stageId).ToList();
            if (performances.Count == 0)
            {
                return NotFound();
            }

            return await Task.FromResult(Ok(performances));
        }

        [HttpPost]
        public async Task<ActionResult<Performance>> AddPerformance([FromBody] Performance performance)
        {
            if (performance == null)
            {
                return BadRequest();
            }

            if (performance.EndTime < performance.StartTime)
            {
                return BadRequest("End time cannot be before start time.");
            }

            var newId = _Performances.Max(s => s.Id) + 1;
            performance.Id = newId;
            _Performances.Add(performance);

            return await Task.FromResult(Created("api/performances", performance));
        }

        [HttpPatch]
        public async Task<ActionResult<Performance>> UpdatePerformance([FromBody] Performance performance)
        {
            if (performance == null)
            {
                return BadRequest();
            }

            if (performance.EndTime < performance.StartTime)
            {
                return BadRequest("End time cannot be before start time.");
            }

            var existingPerformance = _Performances.FirstOrDefault(s => s.Id == performance.Id);

            if (existingPerformance == null)
            {
                return NotFound();
            }

            _Performances.Remove(existingPerformance);
            _Performances.Add(performance);

            return await Task.FromResult(Ok(performance));
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ActionResult<Performance>> DeletePerformance(int id)
        {
            var performance = _Performances.FirstOrDefault(s => s.Id == id);

            if (performance == null)
            {
                return NotFound();
            }

            _Performances.Remove(performance);

            return await Task.FromResult(Ok());
        }
    }
}
