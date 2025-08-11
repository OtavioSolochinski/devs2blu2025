using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PilarInterface.MaoNaMassa
{
    internal class UsuarioSistema : IAuntenticavel
    {
        public bool logado = false;
        public List<Usuario> Usuarios = new List<Usuario>
        {
            new Usuario("Otavio solochinski", 2302),
            new Usuario("Marcio", 2709),
            new Usuario("Bolinha", 1234)
        };
        public static void Autenticar(string nome,int senha)
        {
            foreach (var usuario in Usuarios)
            {
                if(usuario.Nomeusuario == nome && usuario.Senha == senha)
                {
                    Console.WriteLine("Voce é voce realmente");
                    logado = true;
                }
                else
                {
                    Console.WriteLine("Pare de tentar me ludibriar, senha ou usuario incorretos!!");
                }
            }
        }

        public void Deslogar()
        {
            logado = false;
        }
    }
}
