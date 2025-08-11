using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo.Musica
{
    internal class Piano : InstrumentoMusical
    {
        public override void Tocar()
        {
            Console.WriteLine("Som de piano");
        }
    }
}