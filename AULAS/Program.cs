using AULAS.Models;

string Presentation = "Hello, world!";
int Quantity = 10;
double Height = 10.200;
decimal Price = 1.80m;
bool Condition = false;

Console.WriteLine(Presentation);
Console.WriteLine($"The value of the variable Quantity is: {Quantity}");
Console.WriteLine($"The value of the variable Height is: {Height.ToString("0.000")}"); //bem util pois o meu double so aparecia 10.2 agora aparece 10.200.
Console.WriteLine($"The value of the variable Price is: {Price}");
Console.WriteLine($"The value of the variable Condition is: {Condition}");

/* 

Person p = new Person();
p.Name = "Wesley";
p.Age = 25;
p.Present();
*/