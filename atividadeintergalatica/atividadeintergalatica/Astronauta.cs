using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadeintergalatica
{
    public class Astronauta
    {
        public string NomeAstronauta { get; set; }
        public DateTime DataNascimento { get; set; }
        public string PaisOrigem { get; set; }

        public Astronauta(string nome, DateTime dataNascimento, string paisOrigem)
        {
            NomeAstronauta = nome;
            DataNascimento = dataNascimento;
            PaisOrigem = paisOrigem;
        }
    }
}