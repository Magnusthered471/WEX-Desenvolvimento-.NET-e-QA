using AULAS.Models;
/*
positivo || negativo = positivo
positivo && negativo = negativo
positivo || positivo && negativo = !positivo = negativo
 
bool maiorDeIdade = !true;
bool possuiPermissao = false;

if (maiorDeIdade || possuiPermissao)
{
    Console.WriteLine("Pode entrar");

}
else
{

    Console.WriteLine("Nao pode entrar");
}
*/
// Console.WriteLine("Digite uma volgal");
// string letra = Console.ReadLine();


/*
switch (letra)
{
    case "a":
    case "e":
    case "i":
    case "o":
    case "u":
        Console.WriteLine($"A letra ({letra}) é uma vogal.");
        break;
    default:
        Console.WriteLine($"A letra ({letra}) não é uma vogal.");
        break;
}

*/




























































































/*
if (letra == "a" || letra == "e" || letra == "i" || letra == "o" || letra == "u")
{
    Console.WriteLine($"A letra ({letra}) é uma vogal.");
}
else
{
    Console.WriteLine($"A letra ({letra}) não é uma vogal.");
}

*/






/*
int Quantity = 0;
int purchaseQuantity = 0;

if (Quantity == 0)
{
    Console.WriteLine("Compra negada, estoque vazio");
}
else if (Quantity >= purchaseQuantity)
{
    Console.WriteLine("Compra realizada com sucesso!");

}
else
{
    Console.WriteLine("Compra negada, estoque insuficiente");
}
*/    
/*
string a = "10";
int b = 0;
int.TryParse(a, out b);
Console.WriteLine(b);
*/
/*
int a = 10; // < --- Implicit conversion, converte o valor de a para double, pois double é maior que int.
double b = a;

Console.WriteLine(b);
*/
/*
string b = a.ToString(): // < --- Onipresente, converte o valor de a para string  tem para todos os tipos de dados, inclusive para string.
Console.WriteLine(a);
*/
// Cast - Casting
/*
int a = Convert.ToInt32("10");
int a = int.Parse("20");
Console.WriteLine(a); 
*/























/*
int a = 10;
int b = 20;
int c = a + b;
c += 5;


string Presentation = "Hello, world!";
int Quantity = 10;
Quantity = 1;
double Height = 10.200;
Height = 3.300;
decimal Price = 1.80m;
Price = 1.800m;
bool Condition = false;
Condition = !true;

Console.WriteLine(Presentation);
Console.WriteLine($"The value of the variable Quantity is: {Quantity}");
Console.WriteLine($"The value of the variable Height is: {Height.ToString("0.000")}"); //bem util pois o meu double so aparecia 10.2 agora aparece 10.200.
Console.WriteLine($"The value of the variable Price is: {Price}");
Console.WriteLine($"The value of the variable Condition is: {Condition}");

Person p = new Person();
p.Name = "Wesley";
p.Age = 25;
p.Present();

DateTime data = DateTime.Now.AddDays(365);
Console.WriteLine(data.ToString("dd/MM/yyyyy HH:ss"))
*/