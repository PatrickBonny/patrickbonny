using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nastya_7._1_
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.Write("1 часть ,2 часть: ");
            int a = Convert.ToInt32(Console.ReadLine());
            switch (a)
            {
                case 1:
                    Console.Write("Введите начальное значение х минимальное(не должно ровняться нулю): ");
                    double Min = Double.Parse(Console.ReadLine());

                    Console.Write("Введите начальное значение х максимальное: ");
                    double Max = Double.Parse(Console.ReadLine());

                    Console.Write("Введите шаг: ");
                    double DX = Double.Parse(Console.ReadLine());


                    double x, y1, SUM;
                    SUM = 0;

                    for (x = Min; x <= Max; x += DX)
                    {
                        y1 = Math.Pow(Math.Cos(x - Math.Sqrt(3 * x / (x + 53 * 9 * x * x))), 4);
                        Console.WriteLine("x={0}\t y={1}", x, y1);

                        SUM+= Math.Sin(y1);

                    }

                    Console.WriteLine("Сумма синусов всех промежуточных значений: {0}", SUM);
                    break;
                case 2:
                    Console.WriteLine("Введите начальное значение X1MIN:");
                    double x1min = Double.Parse(Console.ReadLine());
                    Console.WriteLine("Введите конечное значение X1MAX:");
                    double x1max = Double.Parse(Console.ReadLine());
                    Console.WriteLine("Введите прирост DX1:");
                    double dx1 = Double.Parse(Console.ReadLine());
                    Console.WriteLine("Введите начальное значение X2MIN:");
                    double x2min = Double.Parse(Console.ReadLine());
                    Console.WriteLine("Введите конечное значение X2MAX:");
                    double x2max = Double.Parse(Console.ReadLine());
                    Console.WriteLine("Введите прирост DX2:");
                    double dx2 = Double.Parse(Console.ReadLine());
                    double y2;
                    double SUM2 = 0;
                    double x1 = x1min;
                    while (x1 <= x1max)
                    {
                        double x2 = x2min;
                        while (x2 <= x2max)
                        {
                            y2 = (Math.Log10(x2)) / (Math.Pow(0.6 * x1 * Math.Sin(x2) * Math.Pow(Math.Cos(x1),4), 1.0 / 5));
                            Console.WriteLine($"x1 = {x1:E}\tx2 = {x2:E}\t\t y = {y2:E}");
                            x2 += dx2;
                            if (y2 > 0)
                                SUM2 += Math.Sin(y2);
                        }
                        x1 += dx1;
                    }
                    Console.WriteLine($"Сумма синусов всех промежуточных значений которые больше 0:{SUM2}");

                    break;
                default:
                    Console.WriteLine("Введите 1 или 2");
                    break;
            }

            Console.ReadKey();
        }
    }
}
