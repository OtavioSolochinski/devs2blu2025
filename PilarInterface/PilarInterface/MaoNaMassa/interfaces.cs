using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PilarInterface.MaoNaMassa
{
    internal interface IAuntenticavel
    {
        void Autenticar(string nome, int senha);
        void Deslogar();
    }
}
