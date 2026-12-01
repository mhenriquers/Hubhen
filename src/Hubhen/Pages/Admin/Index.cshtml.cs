using Hubhen.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Hubhen.Pages.Admin;

public class IndexModel(AppDbContext db) : PageModel
{
    public List<Project> Projects { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Projects = await Ordered().ToListAsync();
    }

    public async Task<IActionResult> OnPostMoveAsync(int id, int direction)
    {
        var list = await Ordered().ToListAsync();
        var i = list.FindIndex(p => p.Id == id);
        var j = i + Math.Sign(direction);
        if (i >= 0 && j >= 0 && j < list.Count)
        {
            (list[i], list[j]) = (list[j], list[i]);
            for (var k = 0; k < list.Count; k++) list[k].SortOrder = k;
            await db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleAsync(int id)
    {
        var p = await db.Projects.FindAsync(id);
        if (p is not null)
        {
            p.IsVisible = !p.IsVisible;
            await db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var p = await db.Projects.FindAsync(id);
        if (p is not null)
        {
            db.Projects.Remove(p);
            await db.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    private IQueryable<Project> Ordered() =>
        db.Projects.OrderBy(p => p.SortOrder).ThenBy(p => p.Id);
}
