using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PokedexWeb.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Altura { get; set; }
        public double Peso { get; set; }
        public int Experiencia { get; set; }
        public string Imagen { get; set; }
        public string Tipo { get; set; }
        public string Habilidades { get; set; }
    }
}