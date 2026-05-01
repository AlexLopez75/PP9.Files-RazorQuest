using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VideoGameManager.Models;
using VideoGameManager.Services;

namespace VideoGameManager.Pages.Games
{
    public class EditModel : PageModel
    {
        private readonly GamesService _gameService;

        public EditModel(GamesService gameService)
        {
            _gameService = gameService;
        }

        [BindProperty]
        public Game Game { get; set; } = default!;

        public IActionResult OnGet(int id)
        {
            Game = _gameService.GetById(id);
            if (Game == null)
            {
                return NotFound();
            }
            return Page();
        }

        public IActionResult OnPost() 
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _gameService.Update(Game);
            return RedirectToPage("./Index");
        }
    }
}
