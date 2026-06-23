double maiortemp;
double menortemp;
double temperatura;
Console.WriteLine("Digite a temperatura:");
temperatura = double.Parse(Console.ReadLine());

maiortemp = temperatura;
menortemp = temperatura;

for(int i = 1; i <= 8; i++)
{
    Console.WriteLine("Digite a temperatura:");
    temperatura = double.Parse(Console.ReadLine());
    if (temperatura > maiortemp)
    {
        maiortemp = temperatura;
    }
    if (temperatura < menortemp)
    {
        menortemp = temperatura;
    }
}

Console.WriteLine("e a maior temperatura :" + maiortemp);

Console.WriteLine("e a menor temperatura :" + menortemp);