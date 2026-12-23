using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalSite.Services; 
using PersonalSite.Models;

namespace PersonalSite.Pages;

public class IndexModel : PageModel
{
    private readonly EntryService _entries;
    public string Greeting { get; set; } = "";

    public IndexModel(EntryService entries)
    {
        _entries = entries;
    }
    public List<Entry> Experience { get; set; } = new List<Entry>();

    public List<Entry> Awards { get; set; } = new List<Entry>();

    public List<Entry> Education { get; set; } = new List<Entry>();

    public void OnGet()
    {
        Experience = _entries.Load<Entry>("experience");
        Awards = _entries.Load<Entry>("awards");
        Education = _entries.Load<Entry>("education");
    }

}
