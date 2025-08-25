using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Pages
{
    public class AddProductModel : PageModel
    {
        [BindProperty]
        public ProductInputModel Product { get; set; }

        public bool FormSubmitted { get; private set; }

        public AddProductModel()
        {
            Product = new ProductInputModel();
        }

        public void OnGet()
        {
            FormSubmitted = false;
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            FormSubmitted = true;

            return Page();
        }
    }

    public class ProductInputModel
    {
        [Required(ErrorMessage = "O nome do produto é obrigatório")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo {1} caracteres")]
        public string Name { get; set; }

        [Required(ErrorMessage = "O preço do produto é obrigatório")]
        [Range(0.01, 99999.99, ErrorMessage = "O preço deve estar entre {1} e {2}")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
    }
}