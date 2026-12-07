using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vista.Web.Data;

namespace Vista.Web.Pages.WorkshopPages;

public class IndexModel : PageModel
{
    private readonly WorkshopsContext _context;

    public IndexModel(WorkshopsContext context)
    {
        _context = context;
    }

    public IList<Workshop> Workshop { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Workshop = await _context.Workshops.ToListAsync();
    }
}
