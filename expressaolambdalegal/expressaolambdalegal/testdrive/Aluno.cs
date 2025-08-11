using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace expressaolambdalegal.testdrive
{
    internal class Aluno
    {
        public string Nome { get; set; }
        public int Matricula { get; set; }
        public decimal Nota { get; set; }
        public decimal Frequencia { get; set; }


        public Aluno(string nome, int matricula, decimal nota, decimal frequencia)
        {
            Nome = nome;
            Matricula = matricula;
            Nota = nota;
            Frequencia = frequencia;
        }
    }
}
