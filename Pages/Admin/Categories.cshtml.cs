using IlyassFormation.Models;
using IlyassFormation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IlyassFormation.Pages.Admin
{
    public class CategoriesModel : PageModel
    {
        private readonly IServices<Categorie> _categories;

        public CategoriesModel(IServices<Categorie> categories)
        {
            _categories = categories;
        }

        [BindProperty]
        public Categorie Input { get; set; } = new();

        public List<Categorie> Categories { get; private set; } = new();

        [TempData]
        public string? Flash { get; set; }

        public async Task OnGetAsync() => Categories = await _categories.GetAll();

        public async Task<IActionResult> OnPostSaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Input.Nom))
                ModelState.AddModelError("Input.Nom", "A name is required.");

            if (!ModelState.IsValid)
            {
                Categories = await _categories.GetAll();
                return Page();
            }

            if (Input.Id > 0)
            {
                await _categories.Update(Input.Id, Input);
                Flash = $"Catégorie « {Input.Nom} » mise à jour.";
            }
            else
            {
                await _categories.Create(Input);
                Flash = $"Catégorie « {Input.Nom} » ajoutée.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _categories.Delete(id);
            Flash = "Catégorie supprimée.";
            return RedirectToPage();
        }
    }
}
