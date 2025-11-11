namespace ProjetoCalculadora
{
    internal class Calculadora
    {
        public double Num1 { get; set; }
        public double Num2 { get; set; }
        

       
        public Calculadora(double num1, double num2)
        {
            Num1 = num1 ;
            Num2 = num2;
            
        }


        public void Somar()
        {
            double Resultado = Num1 + Num2;
            Console.WriteLine("Resultado da soma: " + Resultado);
        }

        public void Diminuir()
        {
            double Resultado = Num1 - Num2;
            Console.WriteLine("Resultado da subtração: " + Resultado);
        }
        public void Multiplicar()
        {
            double Resultado = Num1 * Num2;
            Console.WriteLine("Resultado da multiplicação: " + Resultado);
        }
        public void Divide()
        {
            double Resultado = Num1 / Num2;
            Console.WriteLine("Resultado da divisão: " + Resultado);
        }
    }
}
