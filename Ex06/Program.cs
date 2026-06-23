Console.WriteLine("Hello, World!");
double somaKwh = 0;
double consumo, mediaConsumo;
for (int mes = 1; mes <= 6; mes++)
{
    Console.Write("Digite o consumo do mes " + mes + " (kWh): ");
    consumo = double.Parse(Console.ReadLine());
    somaKwh += consumo; 
}
mediaConsumo = somaKwh / 6; 
if (mediaConsumo > 300)
{
    Console.WriteLine($"Media de consumo:{mediaConsumo:F2}" + "kWh");
    Console.WriteLine("Alerta: Alto Consumo!");
} else 
{
    Console.WriteLine($"Media de consumo: {mediaConsumo:F2}" + "kWh");
    Console.WriteLine("Consumo Normal."); 
}