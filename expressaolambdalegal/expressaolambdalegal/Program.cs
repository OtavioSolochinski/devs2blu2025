using expressaolambdalegal.testdrive;

List<Aluno> Alunos = new List<Aluno>()
{
    new Aluno("Otávio", 342432, 6.7m, 97m),
    new Aluno("Ana Souza", 1001, 8.5m, 4.3m),
    new Aluno("Bruno Lima", 1002, 7.8m, 8.0m),
    new Aluno("Carla Mendes", 1003, 9.2m, 95.5m),
    new Aluno("Daniel Rocha", 1004, 6.4m, 80.0m),
    new Aluno("Eduarda Pires", 1005, 7.0m, 85.7m)
};

var alunosAprovados = Alunos.Where(alunoaleatorio => alunoaleatorio.Nota > 6 && alunoaleatorio.Frequencia > 75);

foreach(Aluno aluno in alunosAprovados)
{
    Console.WriteLine(aluno.Nome);
}