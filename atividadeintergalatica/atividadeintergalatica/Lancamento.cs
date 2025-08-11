using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadeintergalatica
{
    public class Lancamento
    {
        public List<string> astronautasEnvolvidos;
        public string nomeMissao;
        public decimal tempoDuracao;
        public bool sucesso;
        public string descricao;

        public Lancamento(List<string> astronautas, string missao, decimal tempo)
        {
            astronautasEnvolvidos = astronautas;
            nomeMissao = missao;
            tempoDuracao = tempo;
        }
    }
}