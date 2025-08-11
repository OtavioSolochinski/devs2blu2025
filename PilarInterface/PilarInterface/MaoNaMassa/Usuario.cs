using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PilarInterface.MaoNaMassa
{
    internal class Usuario
    {
        public  string Nomeusuario { get; set; }
        public int Senha { get; set; }
        public Usuario(string nome, int senha)
        {
            Nomeusuario = nome;
            Senha = senha;
        }
    }
}
