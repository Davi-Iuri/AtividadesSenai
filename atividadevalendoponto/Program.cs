using System;

class Program
{
    static void Main()
    {
        double[] valor = new double[10];
        int contador = 0;
        double porcen = 0;

        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Informe o {i + 1}° valor: ");
            valor[i] = double.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 10; i++)
        {
            contador = 0; 

            for (int x = 0; x < 10; x++)
            {
                if (valor[i] == valor[x])
                {
                    contador++;
                }
            }

            porcen = (contador * 100.0) / valor.Length;

            Console.WriteLine($"O número {valor[i]} apareceu {contador} vezes, a porcentagem é {porcen:F2}%");
        }
    }
}