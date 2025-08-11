using atividadeintergalatica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace atividadeintergalatica
{
    public class SistemaGalatico
    {
        public static decimal _NumeroLancamentos = 0;
        public static List<Astronauta> Astronautas = new List<Astronauta>();
        public static List<Lancamento> lancamentos = new List<Lancamento>();


        public static void CadastrarAstronauta()
        {
            Console.WriteLine("Informe o nome do astronauta:");
            string nome = Console.ReadLine();


            Console.WriteLine("Informe a data de nascimento (dd/mm/yyyy):");
            DateTime dataNascimento = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Informe o país de origem:");
            string paisOrigem = Console.ReadLine();

            Astronauta astronauta = new Astronauta(nome, dataNascimento, paisOrigem);
            Astronautas.Add(astronauta);

            Console.WriteLine("Astronauta cadastrado com sucesso!");
            Thread.Sleep(3000);
            Console.Clear();
        }


        public static void RealizarLancamento()
        {
            List<string> astronautas = new List<string>();
            string entrada;
            bool temastronauta = false;
            string nomeMissao;
            decimal tempoDemorado;

            do
            {
                Console.WriteLine("Informe o nome do Astronauta ou sair para o proximo passo:");
                entrada = Console.ReadLine();
                foreach (Astronauta astronauta in Astronautas)
                {
                    if (entrada == astronauta.NomeAstronauta)
                    {
                        temastronauta = true;
                    }
                }
                if (entrada.ToLower() != "sair" && temastronauta == true)
                {
                    astronautas.Add(entrada);
                    Console.WriteLine("Astronauta enviado para missão");
                    Thread.Sleep(3000);
                    Console.Clear();
                    temastronauta = false;
                }
                else if (entrada.ToLower() == "sair")
                {
                }
                else
                {
                    Console.WriteLine("Esse astronauta não existe!!");
                }
            } while (entrada != "sair");

            Console.WriteLine("Informe o nome da missão:");
            nomeMissao = Console.ReadLine();

            Console.WriteLine("Informe o tempo demorado em dias:");
            tempoDemorado = int.Parse(Console.ReadLine());

            Lancamento lancamento = new Lancamento(astronautas, nomeMissao, tempoDemorado);
            lancamentos.Add(lancamento);

            Console.WriteLine("Lançamento realizado");
            _NumeroLancamentos++;
            Thread.Sleep(3000);
            Console.Clear();
        }
        public static void AtualizarResultadoMissao()
        {
            bool jafoi = true;
            bool nomemissaoinformado = true;
            Lancamento missaoSelecionada = null;
            while (nomemissaoinformado == true && jafoi == true)
            {
                Console.WriteLine("Qual missao você deseja?");
                string nomeMissao = Console.ReadLine();
                foreach (Lancamento lancamento in lancamentos)
                {
                    if (nomeMissao == lancamento.nomeMissao)
                    {
                        missaoSelecionada = lancamento;
                    }
                }

                if (missaoSelecionada != null)
                {

                    Console.WriteLine($"\nInformações da missão:\nAstronautas envolvidos:");
                    foreach (string astronauta in missaoSelecionada.astronautasEnvolvidos)
                    {
                        Console.WriteLine($"astronauta {astronauta}");
                    }
                    Console.WriteLine($"Nome da missao: {missaoSelecionada.nomeMissao}\nTempo demorado: {missaoSelecionada.tempoDuracao} dias\nEssa missão foi bem sucedida?Sim ou Não?");
                    string sucesso = Console.ReadLine();
                    if (sucesso.ToUpper() == "SIM")
                    {
                        missaoSelecionada.sucesso = true;
                    }
                    else if (sucesso.ToUpper() == "NAO" || sucesso.ToUpper() == "NÃO")
                    {
                        missaoSelecionada.sucesso = false;
                    }
                    else
                    {
                        Console.WriteLine("Somente sim ou nao!!!");
                    }
                    Console.WriteLine("Detalhes da missão:");
                    missaoSelecionada.descricao = Console.ReadLine();
                    Console.WriteLine("Missao atualizada!!!");
                    Thread.Sleep(3000);
                    Console.Clear();
                    break;
                }
                else
                {
                    nomemissaoinformado = false;
                    Console.WriteLine("Essa missão não existe");

                }
                jafoi = false;
                Thread.Sleep(3000);
                Console.Clear();



            }
        }
        public static void VerTodasMissoes()
        {
            foreach (Lancamento lancamento in lancamentos)
            {
                Console.WriteLine("-----------------------------");
                Console.WriteLine($"Informações da Missão:\nNome da missao: {lancamento.nomeMissao}\nTempo demorado: {lancamento.tempoDuracao} dias\nSucesso:{lancamento.sucesso}\ndetalhes:{lancamento.descricao}");
                Console.WriteLine($"\nAstronautas envolvidos:");
                foreach (string astronauta in lancamento.astronautasEnvolvidos)
                {
                    Console.WriteLine($"Astronauta {astronauta}");
                }
                Console.WriteLine();
                Console.WriteLine();
                
            }
            Console.WriteLine("-----------------------------");
            Console.WriteLine("\ndigite ENTER para prosseguir");
            Console.ReadLine();
            Console.Clear();
        }
        public static void LancamentosRealizados()
        {
            Console.WriteLine($"Ja foi realizado {_NumeroLancamentos} lançamentos");
            Thread.Sleep(3000);
            Console.Clear();
        }
    }
}