using System.Collections.Generic;
using cake_factory_IECL.Src.core.entities;

namespace cake_factory_IECL.Src.application
{
    public interface IPostreService
    {
        IEnumerable<Fruta> ListarFrutas();
        IEnumerable<Fruta> FiltrarNoruega();
        IEnumerable<Postre> FiltrarMango();
        IEnumerable<Postre> FiltrarEcuador();
    }
}
