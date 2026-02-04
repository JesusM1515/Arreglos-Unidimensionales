namespace Arreglos_Unidimensionales
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ventas diarias");
            VentasDiarias();
            Console.WriteLine("-------------------------------------------------------");

            Console.WriteLine("Temperaturas");
            Temperatura();
            Console.WriteLine("-------------------------------------------------------");

            Console.WriteLine("Inversion de arreglo (6 numeros)");
            InvertirArreglo();
        }

        public static void VentasDiarias()
        {
            double[] ventas = new double[7];

            //Registro de ventas
            for (int i = 0; i < ventas.Length; i++)
            {
                Console.WriteLine($"Ingrese la venta del dia {i + 1}");
                ventas[i] = double.Parse(Console.ReadLine());
            }

            //Total de ventas
            double total = 0;

            for (int i = 0; i < ventas.Length; i++)
            {
                total += ventas[i];
            }

            //Promedio de ventas
            double promedio = total/ventas.Length;

            //Dia con mas ventas
            double ventaMax = ventas[0];
            int dia = 0;

            for (int i = 1; i < ventas.Length; i++)
            {
                if (ventas[i] > ventaMax)
                {
                    ventaMax = ventas[i];

                    dia = i;
                }
            }

            Console.WriteLine($"\nTotal vendido en la semana: {total}"); 
            Console.WriteLine($"Promedio diario: {promedio}"); 
            Console.WriteLine($"Dia con la mayor venta: dia {dia + 1} con {ventaMax}");
        }

        public static void Temperatura()
        {
            double[] temperaturas = new double[10];
            
            //Registro de temperaturas
            for (int i = 0; i < temperaturas.Length; i++)
            {
                Console.WriteLine($"Ingrese la temperatura para el dia {i + 1}");
                temperaturas[i] = double.Parse(Console.ReadLine());
            }

            double tempMax = temperaturas[0];
            double tempMin = temperaturas[0];
            double suma = 0;
            int diasSobre30 = 0;

            //Determianar temperatura mas alta, baja y cuantos dias estuvieron por encima de 30°C
            for (int i = 0; i < temperaturas.Length; i++)
            {
                double temp = temperaturas[i];
                suma += temp;

                if (temp > tempMax)
                tempMax = temp;

                if (temp < tempMin)
                tempMin = temp;

                if (temp > 30)
                diasSobre30++;
            }
            
            //Promedio
            double promedio = suma / temperaturas.Length;

            Console.WriteLine($"\nTemperatura mas alta: {tempMax}°C");
            Console.WriteLine($"Temperatura mas baja: {tempMin}°C");
            Console.WriteLine($"Promedio: {promedio:F2}°C");
            Console.WriteLine($"Dias por encima de 30°C: {diasSobre30}");
        }

        public static void InvertirArreglo()
        {
            int[] numeros = new int[6];
            
            //Registrar de numeros
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.WriteLine($"Ingresar numero");
                numeros[i] = int.Parse(Console.ReadLine());
            }
            
            //Orden inverso
            Console.WriteLine("\nNumeros en orden inverso");
            for (int i = numeros.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(numeros[i]);
            }
        }
    }
}
