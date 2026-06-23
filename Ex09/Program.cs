double totalBruto = 0;
double totalDescontos = 0;
double totalFinal = 0;
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"Digite o preco do item {i}: ");
    double preco = double.Parse(Console.ReadLine());
    totalBruto += preco; double desconto; 
    if (preco > 100.0)
    {
        desconto = preco * 0.10;
    } else 
    {
        desconto = preco * 0.05;
    } totalDescontos += desconto;
}
totalFinal = totalBruto - totalDescontos; Console.WriteLine("Resumo da compra!");