using Hubhen.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Hubhen.Pages.Admin;

public class EditModel(AppDbContext db) : PageModel
{
    [BindProperty]
    public Project Project { get; set; } = new();

    [FromRoute]
    public int? Id { get; set; }

    public bool IsNew => Id is null;

    public async Task<IActionResult> OnGetAsync()
    {
        if (IsNew) return Page();

        var p = await db.Projects.FindAsync(Id);
        if (p is null) return NotFound();
        Project = p;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        Project? p;
        if (IsNew)
        {
            var max = await db.Projects.MaxAsync(x => (int?)x.SortOrder) ?? -1;
            p = new Project { SortOrder = max + 1 };
            db.Projects.Add(p);
        }
        else
        {
            p = await db.Projects.FindAsync(Id);
            if (p is null) return NotFound();
        }

        p.Title = Project.Title.Trim();
        p.Description = string.IsNullOrWhiteSpace(Project.Description) ? null : Project.Description.Trim();
        p.Url = Project.Url.Trim();
        p.IsVisible = Project.IsVisible;

        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
