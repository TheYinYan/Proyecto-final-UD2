
using System;

namespace Proyecto_final_UD2.Models
{
    public class Prenda
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int CategoriaId { get; set; }
        public string TipoPrenda { get; set; }
        public string Color { get; set; }
        public string Temporada { get; set; }
        public string Estilo { get; set; }
        public string Descripcion { get; set; }
        public string Icono { get; set; }
    }
}
