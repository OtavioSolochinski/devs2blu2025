#region aula 1
////const string nome_fundador = "Otavio solochinski";

////const int raiz_quadrada_25 = 5;

////float pi = 3.1415f;

////bool legal = false;

////string top = "abcedario";

////double numero = 5;

////char a = 'a';

////Console.WriteLine("qual dia voce nasceu?");
////var diaTexto = Console.ReadLine();

////Console.WriteLine("qual mes que vc nasceu?");
////var mesTexto = Console.ReadLine();

////Console.WriteLine("qual ano vc nasceu?");
////var anoTexto  = Console.ReadLine();

////int dia = int.Parse(diaTexto);
////int mes = int.Parse(mesTexto);
////int ano = int.Parse(anoTexto);


//////Console.WriteLine($"Data de nascimento: {dia}/{mes}/{ano}");

////var data = new DateTime(ano, mes, dia);
////Console.WriteLine(data.ToString("dd/MM/yyyy"));

////Console.WriteLine($"5 + 7= {5 + 7}");
////Console.WriteLine($"5 - 7 = {5 - 7}");
////Console.WriteLine($"2 * 10= {2 * 10}");
////Console.WriteLine($"10 / 3= {10.0 / 3.0}");
////Console.WriteLine($"10 % 3= {10 % 3}");


////var B = 10;
////Console.WriteLine($"B = {B}");

////B = 20;
////Console.WriteLine($"B = {B}");

////B += 30;
////Console.WriteLine($"B = {B}");

////B -= 25;
////Console.WriteLine($"B = {B}");

////B *= 250;
////Console.WriteLine($"B = {B}");

////B /= 125;
////Console.WriteLine($"B = {B}");

////B %= 1;
////Console.WriteLine($"B = {B}");

////B++;
////Console.WriteLine($"B = {B}");

////B--;
////Console.WriteLine($"B = {B}");


////Console.WriteLine($"B = {B}");

////var resultado = 10.3 / 6.36;
////Console.WriteLine(resultado);

////var resultadoBonito = resultado.ToString("F2");
////Console.WriteLine(resultadoBonito);

////var numeroInteiro = 23;
////Console.WriteLine($"{numeroInteiro}");
////Console.WriteLine($"{numeroInteiro.ToString("D5")}");

////Console.WriteLine(1 == 1);
////Console.WriteLine(1 != 1);

////Console.WriteLine(1 > 1);
////Console.WriteLine(1 < 1);
////Console.WriteLine(1 >= 1);
////Console.WriteLine(1 <= 1);
////Console.WriteLine(1 == 1);

////int media = 10;
////int presenca = 69;
////Console.WriteLine(media >= 7 && presenca >= 75);

////bool tenhoBicicleta = false;
////bool tenhoPasse = false;
////bool tenhoCarro = false;

////Console.WriteLine(tenhoBicicleta || tenhoPasse || tenhoCarro);

////bool tahQuente = true;
////Console.WriteLine(!tahQuente);


////string resultadoTernario = tahQuente ? "vai pegar" : "nao vai pegar";
////string saida = $"hoje o chevete {resultadoTernario}";

////Console.WriteLine(saida);


////----------------------------------------------------------------------------------------//

////ATIVIDADE ARITMETICAS

////exercicio 01

//Console.WriteLine("primeiro numero:");
//var numero1 = Console.ReadLine();
//Console.WriteLine("segundo numero:");
//var numero2 = Console.ReadLine();

//Console.WriteLine($"A soma deu:{int.Parse(numero1) + int.Parse(numero2)}");

////exercicio 02

//Console.WriteLine("primeiro numero:");
//var numero3 = Console.ReadLine();
//Console.WriteLine("segundo numero:");
//var numero4 = Console.ReadLine();

//Console.WriteLine($"A diferença é: {int.Parse(numero3) - int.Parse(numero4)}");

////exercicio 03

//Console.WriteLine("primeiro numero:");
//var numero5 = Console.ReadLine();
//Console.WriteLine("segundo numero:");
//var numero6 = Console.ReadLine();

//Console.WriteLine($"O produto dos dois numero é: {int.Parse(numero5) * int.Parse(numero6)}");

////exercicio 04

//Console.WriteLine("primeiro numero:");
//var numero7 = Console.ReadLine();
//Console.WriteLine("segundo numero:");
//var numero8 = Console.ReadLine();

//Console.WriteLine(int.Parse(numero7) < int.Parse(numero8));

////exercicio 05

//Console.WriteLine("primeiro numero:");
//var numero9 = Console.ReadLine();
//Console.WriteLine("segundo numero:");
//var numero10 = Console.ReadLine();

//Console.WriteLine(int.Parse(numero9) <= int.Parse(numero10));

////ATIVIDADE ATRIBUIÇÃO

////exercicio 01

//int a;

//Console.WriteLine("que valor quer atribuir?");
//a = int.Parse(Console.ReadLine());
//Console.WriteLine(a);

////exercicio 02

//int b;
//b = 2;

//Console.WriteLine("valor atribuido sera:");
//b += int.Parse(Console.ReadLine());
//Console.WriteLine(b);

////exercicio 03

//int c;
//c = 3;

//Console.WriteLine("escolha um numero para subtrair:");
//c -= int.Parse(Console.ReadLine());
//Console.WriteLine(c);

////exercicio 04

//int d;
//d = 5;
//Console.WriteLine("qual numero sera multiplicado pela variavel?");
//d *= int.Parse(Console.ReadLine());
//Console.WriteLine(d);

////exercicio 05

//int e;
//e = 8;
//Console.WriteLine("por qual numero a variavel vai ser dividida?");
//e /= int.Parse(Console.ReadLine());
//Console.WriteLine(e);

////ATIVIDADE RELACIONAIS

////exercicio 01

//Console.WriteLine("primeiro numero:");
//int number1 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int number2 = int.Parse(Console.ReadLine());
//Console.WriteLine(number1 == number2);

////exercicio 02

//Console.WriteLine("primeiro numero:");
//int number3 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int number4 = int.Parse(Console.ReadLine());
//Console.WriteLine(number3 != number4);

////exercicio 03

//Console.WriteLine("primeiro numero:");
//int number5 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int number6 = int.Parse(Console.ReadLine());
//Console.WriteLine(number5 > number6);

////exercicio 04

//Console.WriteLine("primeiro numero:");
//int number7 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int number8 = int.Parse(Console.ReadLine());
//Console.WriteLine(number7 < number8);

////exercicio 05

//Console.WriteLine("primeiro numero:");
//int number9 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int number10 = int.Parse(Console.ReadLine());
//Console.WriteLine(number9 >= number10);

////ATIVIDADE LOGICOS

////exercicio 01 

//Console.WriteLine("primeiro numero:");
//int numero_inteiro1 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int numero_inteiro2 = int.Parse(Console.ReadLine());
//Console.WriteLine(numero_inteiro1 > 0 && numero_inteiro2 > 0);

////exercicio 02

//Console.WriteLine("primeiro numero:");
//int numero_inteiro3 = int.Parse(Console.ReadLine());
//Console.WriteLine("segundo numero:");
//int numero_inteiro4 = int.Parse(Console.ReadLine());
//Console.WriteLine(numero_inteiro3 < 0 || numero_inteiro4 < 0);

////ATIVIDADE TERNÁRIOS

////exercicio 01

//Console.WriteLine("qual sua idade?");
//int idade = int.Parse(Console.ReadLine());
//var resultado = idade >= 18 ? "Maior de idade" : "Menor de idade";
//Console.WriteLine(resultado);

////exercicio 02

//Console.WriteLine("escolha seu numero:");
//int numero_aleatorio = int.Parse(Console.ReadLine());
//Console.WriteLine(numero_aleatorio % 2 == 0 ? "par" : "impar");

////exercicio 03

//Console.WriteLine("escolha seu numero:");
//int numero_aleatorio2 = int.Parse(Console.ReadLine());
//Console.WriteLine(numero_aleatorio2 > 0 ? " positivo": (numero_aleatorio2 < 0 ?"negativo" : "zero"));
#endregion


//Console.WriteLine("me informe a sua idade :)");
//var idade = int.Parse(Console.ReadLine());
//if (idade > 50)
//{
//    Console.WriteLine("voce é muito experiente!");
//}
//else if(idade >= 18)
//{
//    Console.WriteLine("voce é maior de idade");
//}
//else
//{
//    Console.WriteLine("voce é menor de idade");
//}

Console.WriteLine("qual o seu nome?");
var resultado = Console.ReadLine();

if (resultado.ToLower() == "maria" || resultado.ToLower() == "ana" || resultado.ToLower() == "joão" || resultado.ToLower() == "José" || resultado.ToLower() == "Carlos")
{
    Console.WriteLine($"Pode entrar {resultado}!");
}
else
{
    Console.WriteLine($"Desculpe {resultado}, mas seu nome não está na lista");
}