using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vista.Web.Data;

namespace Vista.Web.Pages.StaffPages;

public class DetailsModel : PageModel
{
    private readonly WorkshopsContext _context;
    public DetailsModel(WorkshopsContext context)
    {
        _context = context;
    }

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
}
