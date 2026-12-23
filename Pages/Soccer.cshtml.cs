using Microsoft.AspNetCore.Mvc.RazorPages;
using PersonalSite.Services; 
using PersonalSite.Models;

namespace PersonalSite.Pages;
public class SoccerModel : PageModel
{
    private readonly EntryService _entries;
    public List<Clip> Clips { get; set; } = new List<Clip>();

    public SoccerModel(EntryService entries)
    {
        _entries = entries;
    }

    public void OnGet()
    {
        Clips = _entries.Load<Clip>("soccer");
    }
}