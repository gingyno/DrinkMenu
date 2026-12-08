using DrinkWeb.Models;
using DrinkWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DrinkWeb.Pages
{
    public class CategoryModel : PageModel
    {
        private readonly ApiService _apiService;

        public DrinksWrapper? Wrapper { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Category { get; set; }

        public CategoryModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task OnGet(string category)
        {
            Wrapper = await _apiService.GetDrinksByCategory(category);
        }
    }
}