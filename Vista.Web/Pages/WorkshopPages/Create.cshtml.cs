using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vista.Web.Data;

namespace Vista.Web.Pages.WorkshopPages;

public class CreateModel : PageModel
{
    private readonly WorkshopsContext _context;

    public CreateModel(WorkshopsContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Workshop Workshop { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Workshops.Add(Workshop);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
