using PokedexWeb.Services;
using PokedexWeb.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PokedexWeb.Controllers
{
    public class PokemonController : Controller
    {
        private readonly PokemonApiService _service =
            new PokemonApiService();

        public async Task<ActionResult> Index()
        {
            try
            {
                var pokemones = await _service.GetListAsync();

                return View(pokemones.results);
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "No se pudo conectar con la API.";

                return View(new List<PokemonItem>());
            }
        }

        public async Task<ActionResult> Details(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return RedirectToAction("Index");
            }

            try
            {
                var pokemon = await _service.GetByNameAsync(name);

                return View(pokemon);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "No se pudo encontrar el Pokemon o consultar la API.";

                return RedirectToAction("Index");
            }
        }
    }
}