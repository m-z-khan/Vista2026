using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vista.Web.Data;

namespace Vista.Web.Pages.StaffPages;

public class DeleteModel : PageModel
{
    private readonly WorkshopsContext _context;

    public DeleteModel(WorkshopsContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Staff Staff { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var staff = await _context.Staff.FirstOrDefaultAsync(m => m.Id == id);
        if (staff is null)
        {
            return NotFound();
        }
        else
        {
            Staff = staff;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var staff = await _context.Staff.FindAsync(id);
        if (staff != null)
        {
            Staff = staff;
            _context.Staff.Remove(Staff);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
