using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VideoGameManager.Models;
using VideoGameManager.Services;

namespace VideoGameManager.Pages.Games
{
    public class IndexModel : PageModel
    {
        private readonly GamesService _service;
        public IndexModel(GamesService service) => _service = service;

        public List<Game> Games { get; set; } = new();

        public void OnGet() => Games = _service.GetAll();
    }

}
