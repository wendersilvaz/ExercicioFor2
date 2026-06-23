double saldo;

Console.WriteLine("Digite o aporte inicial:");
saldo = double.Parse(Console.ReadLine());

for (int mes = 1; mes <= 12; mes++)
{
    saldo = saldo * 1.006;
    Console.WriteLine($"Mes {mes}: Saldo = R$ {saldo:F2}");
}

