using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YogaConnect.Models;
using YogaConnect.Services.interfaces;

namespace YogaConnect.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class LessonsController : ControllerBase
    {
        private readonly ILessonServices _service;
        public LessonsController(ILessonServices service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetTitles()
            => Ok(await _service.GetAllLessonTitlesAsync());

        [HttpGet("{uname}/learning-count")]
        public async Task<IActionResult> GetCount(string uname)
        {
            var count = await _service.GetUserLearningCountAsync(uname);
            if (count == null) return NotFound(new { Message = "User not found" });

            return Ok(new { Username = uname, LearningCount = count });
        }

        [HttpDelete("{uname}/learning-count")]
        public async Task<IActionResult> DeleteProgress(string uname)
        {
            var success = await _service.ClearUserProgressAsync(uname);
            return success ? Ok(new { Message = "Progress cleared" }) : NotFound("User not found");
        }

        [HttpPost("{uname}/{lesson_id}")]
        public async Task<IActionResult> AddProgress(string uname, int lesson_id)
        {
            var (result, error) = await _service.MarkLessonAsLearnedAsync(uname, lesson_id);

            if (error != null) return Ok(new { Message = error });

            return Ok(result);
        }


        [HttpGet("{uname}")]
        public async Task<IActionResult> GetOrCreateUser(string uname)
        {
            var user = await _service.EnsureUserExistsAsync(uname);

            return Ok(new
            {
                Message = "User synchronized",
                Username = user.Uname,
                CurrentLearningCount = user.LessonsLearned.Count
            });
        }

    }
}