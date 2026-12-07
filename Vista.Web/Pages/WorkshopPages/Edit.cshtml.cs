using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vista.Web.Data;

namespace Vista.Web.Pages.WorkshopPages;

public class EditModel : PageModel
{
    private readonly WorkshopsContext _context;

    public EditModel(WorkshopsContext context)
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
        Workshop = workshop;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Workshop).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!WorkshopExists(Workshop.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool WorkshopExists(int id)
    {
        return _context.Workshops.Any(e => e.Id == id);
    }
}
