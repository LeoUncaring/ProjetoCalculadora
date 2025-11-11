using ProjetoCalculadora;
using System.Globalization;

namespace Course
{
    public class  Program
    {
        static void Main(string[] args)
        {
            

            Console.WriteLine("Qual operação você deseja realizar? 1 - soma, 2 - subtração, 3 - multiplicação, 4 - divisão ");
            char operacao = char.Parse(Console.ReadLine());
            if (operacao == '1')
            {
                Console.WriteLine("Digite os dois valores da soma: ");
                double v1 = double.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                double v2 = double.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                Calculadora calc = new Calculadora(v1, v2);
                calc.Somar();
            }
            else if (operacao == '2')
            {
                Console.WriteLine("Digite os dois valores da subtração: ");
                double v1 = double.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                double v2 = double.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                Calculadora calc = new Calculadora(v1, v2);
                calc.Diminuir();
            }
            else if (operacao == '3')
            {
                Console.WriteLine("Digite os dois valores da multiplicação: ");
                double v1 = double.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                double v2 = double.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                Calculadora calc = new Calculadora(v1, v2);
                calc.Multiplicar();
            }
            else if (operacao == '4')
            {
                Console.WriteLine("Digite os dois valores da divisão: ");
                double v1 = double.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                double v2 = double.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                Calculadora calc = new Calculadora(v1, v2);
                calc.Divide();
            }
            else
            {
                Console.WriteLine("Operação inválida.");
            }
        }
    }
}