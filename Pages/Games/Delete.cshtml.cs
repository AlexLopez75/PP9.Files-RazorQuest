using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VideoGameManager.Models;
using VideoGameManager.Services;

namespace VideoGameManager.Pages.Games
{
    public class DeleteModel : PageModel
    {
        private readonly GameService _gameService;

        public DeleteModel(GameService gameService)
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

        public IActionResult OnPost(int id)
        {
            if (Game == null)
            {
                return NotFound();
            }
            _gameService.Delete(id);
            return RedirectToPage("./Index");
        }
    }
}
