using PokedexWeb.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace PokedexWeb.Services
{
    public class PokemonApiService
    {
        private static readonly HttpClient client = new HttpClient
        {
            BaseAddress = new Uri("https://pokeapi.co/api/v2/")
        };

        // Primer endpoint
        public async Task<PokemonResponse> GetListAsync()
        {
            var response = await client.GetAsync("pokemon");

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var datos = JsonConvert.DeserializeObject<PokemonResponse>(json);

            response = await client.GetAsync("pokemon?limit=" + datos.count);

            response.EnsureSuccessStatusCode();

            json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<PokemonResponse>(json);
        }

        // Segundo endpoint
        public async Task<Pokemon> GetByNameAsync(string name)
        {
            name = name.Trim().ToLowerInvariant();

            var response = await client.GetAsync(
                "pokemon/" + Uri.EscapeDataString(name));

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            JObject datos = JObject.Parse(json);

            Pokemon pokemon = new Pokemon
            {
                Id = (int)datos["id"],

                Nombre = (string)datos["name"],

                Altura = (double)datos["height"] / 10,

                Peso = (double)datos["weight"] / 10,

                Experiencia = (int?)datos["base_experience"] ?? 0,

                Imagen = (string)datos["sprites"]["front_default"],

                Tipo = string.Join(", ",
                    datos["types"].Select(t =>
                    (string)t["type"]["name"])),

                Habilidades = string.Join(", ",
                    datos["abilities"].Select(a =>
                    (string)a["ability"]["name"]))
            };

            return pokemon;
        }
    }
}