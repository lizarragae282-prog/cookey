using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace cake_factory_IECL.Src.core.entities
{
    public record Postre
    {
        public string Nombre { get; init; }
        public string Descripcion { get; init; }
        public int Calorias { get; init; }
        public double Precio { get; init; }
        public string PaisOrigen { get; init; }
        public List<Fruta> Frutas { get; init; }
    }
}