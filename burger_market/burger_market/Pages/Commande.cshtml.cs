using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace burger_market.Pages
{
    public class CommandeModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Le prénom est obligatoire")]
        public string Prenom { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        public string Telephone { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Merci de sélectionner un burger")]
        public string BurgerChoisi { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "L'adresse de livraison est obligatoire")]
        public string AdresseLivraison { get; set; }

        public bool CommandeEnvoyee { get; set; }

        public List<string> Burgers { get; } = new()
        {
            "Classic Burger",
            "Cheese Burger",
            "Bacon Burger",
            "Veggie Burger"
        };

        public void OnGet()
        {
            CommandeEnvoyee = false;
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            CommandeEnvoyee = true;
            ModelState.Clear();
            return Page();
        }
    }
}
