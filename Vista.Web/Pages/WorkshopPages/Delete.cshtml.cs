using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vista.Web.Data;

namespace Vista.Web.Pages.WorkshopPages;

public class DeleteModel : PageModel
{
    private readonly WorkshopsContext _context;

    public DeleteModel(WorkshopsContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var workshop = await _context.Workshops.FindAsync(id);
        if (workshop != null)
        {
            Workshop = workshop;
            _context.Workshops.Remove(Workshop);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
