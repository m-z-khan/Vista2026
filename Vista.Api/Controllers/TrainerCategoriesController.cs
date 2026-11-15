using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vista.Api.Data;

namespace Vista.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainerCategoriesController : ControllerBase
    {
        private readonly TrainersDbContext _context;

        public TrainerCategoriesController(TrainersDbContext context)
        {
            _context = context;
        }

        // GET: api/TrainerCategories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainerCategory>>> GetTrainerCategories()
        {
            return await _context.TrainerCategories.ToListAsync();
        }

        // GET: api/TrainerCategories/1/IT
        // TrainerCategory has a composite key (TrainerId + CategoryCode)
        [HttpGet("{trainerId}/{categoryCode}")]
        public async Task<ActionResult<TrainerCategory>> GetTrainerCategory(int trainerId, string categoryCode)
        {
            var trainerCategory = await _context.TrainerCategories.FindAsync(trainerId, categoryCode);

            if (trainerCategory == null)
            {
                return NotFound();
            }

            return trainerCategory;
        }

        // POST: api/TrainerCategories
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TrainerCategory>> PostTrainerCategory(TrainerCategory trainerCategory)
        {
            _context.TrainerCategories.Add(trainerCategory);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (TrainerCategoryExists(trainerCategory.TrainerId, trainerCategory.CategoryCode))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetTrainerCategory",
                new { trainerId = trainerCategory.TrainerId, categoryCode = trainerCategory.CategoryCode },
                trainerCategory);
        }

        // DELETE: api/TrainerCategories/1/IT
        [HttpDelete("{trainerId}/{categoryCode}")]
        public async Task<IActionResult> DeleteTrainerCategory(int trainerId, string categoryCode)
        {
            var trainerCategory = await _context.TrainerCategories.FindAsync(trainerId, categoryCode);
            if (trainerCategory == null)
            {
                return NotFound();
            }

            _context.TrainerCategories.Remove(trainerCategory);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TrainerCategoryExists(int trainerId, string categoryCode)
        {
            return _context.TrainerCategories.Any(e => e.TrainerId == trainerId && e.CategoryCode == categoryCode);
        }
    }
}