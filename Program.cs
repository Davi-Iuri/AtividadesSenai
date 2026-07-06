using System;

class Program
{
    static void Main()
    {

        double[] valor = new double[10];
        int par = 0;
        
     
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Informe o {i + 1}º valor: ");
            valor[i] = double.Parse(Console.ReadLine());
        } 

        for (int x = 0; x < 10; x++)
        {
        
            if (valor[x] % 2 == 0)
            {
                par++;
            }
        }

        
        Console.WriteLine($"\nSeu vetor tem {par} número(s) par(es).");
    }
}
