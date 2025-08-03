using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WaterLogger.Data;
using WaterLogger.Models;

namespace WaterLogger.Pages
{
    public class IndexModel : PageModel
    {

        private readonly DbHelper _db;

        public List<WaterLog> Logs { get; set; }

        public IndexModel(DbHelper db) 
        {
            _db = db;
        }

        public void OnGet() 
        { 
            Logs = _db.GetAllLogs();
        }
    }
}
