using FestivalAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FestivalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StageController : Controller
    {
        public static List<Stage> _Stages = new List<Stage>()
        {
            new Stage { Id = 1, Name = "Huvudscen", Capacity = 10000 },
            new Stage { Id = 2, Name = "Kleintorget", Capacity = 2000 },
            new Stage { Id = 3, Name = "Bäckestadsscen", Capacity = 5000 }
        };

        [HttpGet]
        public async Task<ActionResult<List<Stage>>> GetStages()
        {
            return await Task.FromResult(Ok(_Stages));
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<Stage>> GetStage(int id)
        {
            var stage = _Stages.FirstOrDefault(s => s.Id == id);

            if (stage == null)
            {
                return NotFound();
            }

            return await Task.FromResult(Ok(stage));
        }

        [HttpGet]
        [Route("performances")]
        public async Task<ActionResult<List<Performance>>> GetPerformancesByStage(int stageId)
        {
            var performances = PerformanceController._Performances.Where(p => p.Stage.Id == stageId).ToList();
            if (performances.Count == 0)
            {
                return NotFound();
            }

            return await Task.FromResult(Ok(performances));
        }

        [HttpPost]
        public async Task<ActionResult<Stage>> AddStage([FromBody] Stage stage)
        {
            var newId = _Stages.Max(s => s.Id) + 1;
            stage.Id = newId;
            _Stages.Add(stage);

            return await Task.FromResult(Created("api/stages", stage));
        }

        [HttpPatch]
        public async Task<ActionResult<Stage>> UpdateStage([FromBody] Stage stage)
        {
            var existingStage = _Stages.FirstOrDefault(s => s.Id == stage.Id);

            if (existingStage == null)
            {
                return NotFound();
            }

            _Stages.Remove(existingStage);
            _Stages.Add(stage);

            return await Task.FromResult(Ok(stage));
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<ActionResult<Stage>> DeleteStage(int id)
        {
            var stage = _Stages.FirstOrDefault(s => s.Id == id);

            if (stage == null)
            {
                return NotFound();
            }

            _Stages.Remove(stage);

            return await Task.FromResult(Ok());
        }
    }
}
