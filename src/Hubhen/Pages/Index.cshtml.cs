using Hubhen.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Hubhen.Pages;

public class IndexModel(AppDbContext db) : PageModel
{
    public List<Project> Projects { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Projects = await db.Projects
            .Where(p => p.IsVisible)
            .OrderBy(p => p.SortOrder).ThenBy(p => p.Id)
            .ToListAsync();
    }
}
