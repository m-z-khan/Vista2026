using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vista.Web.Data;

namespace Vista.Web.Pages.StaffPages;

public class IndexModel : PageModel
{
    private readonly WorkshopsContext _context;

    public IndexModel(WorkshopsContext context)
    {
        _context = context;
    }

    public IList<Staff> Staff { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Staff = await _context.Staff.ToListAsync();
    }
}
