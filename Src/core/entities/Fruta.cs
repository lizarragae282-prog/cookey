using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace cake_factory_IECL.Src.core.entities
{
    public record Fruta
    {
        public string Nombre { get; init; }
        public string Tipo { get; init; }
        public string PaisOrigen { get; init; }
        public string Sabor { get; init; }
        public string Color { get; init; }
    }
}