using System;
using System.Collections.Generic;
using System.Linq;
using cake_factory_IECL.Src.core.entities;

namespace cake_factory_IECL.Src.application
{
    public class PostreService : IPostreService
    {
        private readonly List<Postre> _postres;

        public PostreService()
        {
            _postres = new List<Postre>
            {
                new Postre
                {
                    Nombre = "Espumilla",
                    Descripcion = "Meringue dessert with fruit pulp",
                    Calorias = 150,
                    Precio = 1.50,
                    PaisOrigen = "Ecuador",
                    Frutas = new List<Fruta>
                    {
                        new Fruta { Nombre = "Guayaba", Tipo = "Tropical", PaisOrigen = "Ecuador", Sabor = "Sweet", Color = "Pink" }
                    }
                },
                new Postre
                {
                    Nombre = "Morocho",
                    Descripcion = "Sweet corn pudding with raisins",
                    Calorias = 300,
                    Precio = 2.00,
                    PaisOrigen = "Ecuador",
                    Frutas = new List<Fruta>()
                },
                new Postre
                {
                    Nombre = "Torta de Banano",
                    Descripcion = "Moist banana cake",
                    Calorias = 350,
                    Precio = 3.00,
                    PaisOrigen = "Ecuador",
                    Frutas = new List<Fruta>
                    {
                        new Fruta { Nombre = "Banana", Tipo = "Tropical", PaisOrigen = "Ecuador", Sabor = "Sweet", Color = "Yellow" }
                    }
                },
                new Postre
                {
                    Nombre = "Come y Bebe",
                    Descripcion = "Fruit salad drink",
                    Calorias = 200,
                    Precio = 2.50,
                    PaisOrigen = "Ecuador",
                    Frutas = new List<Fruta>
                    {
                        new Fruta { Nombre = "Banana", Tipo = "Tropical", PaisOrigen = "Ecuador", Sabor = "Sweet", Color = "Yellow" },
                        new Fruta { Nombre = "Piña", Tipo = "Tropical", PaisOrigen = "Ecuador", Sabor = "Sweet", Color = "Yellow" }
                    }
                },
                new Postre
                {
                    Nombre = "Norwegian Apple Crumble",
                    Descripcion = "Warm apple crumble with a hint of cinnamon",
                    Calorias = 400,
                    Precio = 8.50,
                    PaisOrigen = "Noruega",
                    Frutas = new List<Fruta>
                    {
                        new Fruta { Nombre = "Norwegian Apple", Tipo = "Pome", PaisOrigen = "Noruega", Sabor = "Sweet-tart", Color = "Red" }
                    }
                },
                new Postre
                {
                    Nombre = "Cloudberry Cream",
                    Descripcion = "Cloudberries with whipped cream",
                    Calorias = 350,
                    Precio = 12.00,
                    PaisOrigen = "Noruega",
                    Frutas = new List<Fruta>
                    {
                        new Fruta { Nombre = "Mora de los Pantanos", Tipo = "Berry", PaisOrigen = "Noruega", Sabor = "Tart", Color = "Amber" },
                        new Fruta { Nombre = "Lingonberry", Tipo = "Berry", PaisOrigen = "Noruega", Sabor = "Tart", Color = "Red" }
                    }
                },
                new Postre
                {
                    Nombre = "Mango Delight",
                    Descripcion = "Refreshing mango dessert",
                    Calorias = 250,
                    Precio = 5.00,
                    PaisOrigen = "India",
                    Frutas = new List<Fruta>
                    {
                        new Fruta { Nombre = "Mango", Tipo = "Tropical", PaisOrigen = "India", Sabor = "Sweet", Color = "Yellow" }
                    }
                }
            };
        }

        public IEnumerable<Fruta> ListarFrutas()
        {
            try
            {
                return _postres.SelectMany(p => p.Frutas).Distinct().ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error listing all frutas: {ex.Message}");
                return new List<Fruta>();
            }
        }

        public IEnumerable<Fruta> FiltrarNoruega()
        {
            try
            {
                return _postres.SelectMany(p => p.Frutas)
                               .Where(f => f.PaisOrigen.Equals("Noruega", StringComparison.OrdinalIgnoreCase))
                               .Distinct()
                               .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error filtering frutas from Noruega: {ex.Message}");
                return new List<Fruta>();
            }
        }

        public IEnumerable<Postre> FiltrarMango()
        {
            try
            {
                return _postres.Where(p => p.Frutas.Any(f => f.Nombre.Equals("Mango", StringComparison.OrdinalIgnoreCase)))
                               .OrderByDescending(p => p.Precio) // Added sorting
                               .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error filtering postres with Mango: {ex.Message}");
                return new List<Postre>();
            }
        }

        public IEnumerable<Postre> FiltrarEcuador()
        {
            try
            {
                return _postres.Where(p => p.PaisOrigen.Equals("Ecuador", StringComparison.OrdinalIgnoreCase))
                               .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error filtering postres from Ecuador: {ex.Message}");
                return new List<Postre>();
            }
        }
}
