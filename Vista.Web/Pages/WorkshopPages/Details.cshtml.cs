using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vista.Web.Data;

namespace Vista.Web.Pages.WorkshopPages;

public class DetailsModel : PageModel
{
    private readonly WorkshopsContext _context;
    public DetailsModel(WorkshopsContext context)
    {
        _context = context;
    }

    public Workshop Workshop { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var workshop = await _context.Workshops.FirstOrDefaultAsync(m => m.Id == id);
        if (workshop is null)
        {
            return NotFound();
        }
        else
        {
            Workshop = workshop;
        }

        return Page();
    }
}
