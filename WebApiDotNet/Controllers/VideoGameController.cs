using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebApiDotNet.Data;
using WebApiDotNet.Model;

namespace WebApiDotNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGameController : ControllerBase
    {
        private readonly VideoGameDbContext _context;
        public VideoGameController(VideoGameDbContext context) 
        {
            _context = context;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<VideoGame>>> GetVideoGames()
        {
            var videoGames =  await _context.VideoGames.ToListAsync();

            return Ok(videoGames);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<VideoGame>> GetVideoGameById(int id)
        {
            var game = await _context.VideoGames.FindAsync(id);
            if (game == null)
            {
                return NotFound();
            }
            return Ok(game);
        }
        [HttpPost("CreateVideoGame")]
        public async Task<ActionResult<VideoGame>> CreateVideoGame(VideoGame videoGame)
        {
            if (videoGame == null)
            {
                return BadRequest("Video game cannot be null");
            }
            await _context.VideoGames.AddAsync(videoGame);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVideoGameById), new { id = videoGame.Id }, videoGame);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<VideoGame>> UpdateVideoGame(int id, VideoGame videoGame)
        {
            if (videoGame == null || videoGame.Id != id)
            {
                return BadRequest("Invalid video game data");
            }
            var existingGame = await _context.VideoGames.FindAsync(id);
            if (existingGame == null)
            {
                return NotFound();
            }
            existingGame.Title = videoGame.Title;
            existingGame.Platform = videoGame.Platform;
            existingGame.Developer = videoGame.Developer;
            existingGame.Publisher = videoGame.Publisher;

            _context.VideoGames.Update(existingGame);
            await _context.SaveChangesAsync();

            return Ok(existingGame);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteVideoGame(int id)
        {
             var removeGame = await _context.VideoGames.FindAsync(id);
            if (removeGame == null)
            {
                return NotFound();
            }
            _context.VideoGames.Remove(removeGame);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
