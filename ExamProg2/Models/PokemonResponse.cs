using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Collections.Generic;

namespace PokedexWeb.Models
{
    public class PokemonResponse
    {
        public int count { get; set; }
        public string next { get; set; }
        public string previous { get; set; }
        public List<PokemonItem> results { get; set; }
    }

    public class PokemonItem
    {
        public string name { get; set; }
        public string url { get; set; }
    }
}