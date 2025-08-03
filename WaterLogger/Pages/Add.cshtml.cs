using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WaterLogger.Models;
using WaterLogger.Data;

public class AddModel : PageModel
{
    private readonly DbHelper _db;

    [BindProperty]
    public WaterLog Log { get; set; }

    public AddModel(DbHelper db)
    {
        _db = db;
    }

    public void OnGet()
    {
        Log = new WaterLog { date = DateTime.Today };
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        _db.AddLog(Log);
        return RedirectToPage("Index");
    }
}
