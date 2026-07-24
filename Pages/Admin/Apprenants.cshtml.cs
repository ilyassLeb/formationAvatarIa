using IlyassFormation.Models;
using IlyassFormation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IlyassFormation.Pages.Admin
{
    public class ApprenantsModel : PageModel
    {
        private readonly IServices<Apprenant> _apprenants;

        public ApprenantsModel(IServices<Apprenant> apprenants)
        {
            _apprenants = apprenants;
        }

        [BindProperty]
        public Apprenant Input { get; set; } = new();

        public List<Apprenant> Apprenants { get; private set; } = new();

        [TempData]
        public string? Flash { get; set; }

        public async Task OnGetAsync() => Apprenants = await _apprenants.GetAll();

        public async Task<IActionResult> OnPostSaveAsync()
        {
            if (string.IsNullOrWhiteSpace(Input.Nom))
                ModelState.AddModelError("Input.Nom", "A name is required.");
            if (string.IsNullOrWhiteSpace(Input.Email))
                ModelState.AddModelError("Input.Email", "An email is required.");

            if (!ModelState.IsValid)
            {
                Apprenants = await _apprenants.GetAll();
                return Page();
            }

            if (Input.Id > 0)
            {
                await _apprenants.Update(Input.Id, Input);
                Flash = $"Apprenant « {Input.Nom} » mis à jour.";
            }
            else
            {
                await _apprenants.Create(Input);
                Flash = $"Apprenant « {Input.Nom} » ajouté.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _apprenants.Delete(id);
            Flash = "Apprenant supprimé.";
            return RedirectToPage();
        }
    }
}
