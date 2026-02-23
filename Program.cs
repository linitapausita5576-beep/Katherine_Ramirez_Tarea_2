namespace Tarea_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nota de Estudiantes");
            Console.WriteLine();

            double n1, n2, n3, n4, promedio, sp;
            String nombre, estatus;
            int n;

            string cuerpoTabla = "";

            Console.Write("numero de estudiantes que se desean ingresar: ");
            n = int.Parse(Console.ReadLine());

           
            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine("Ingresar el nombre del o la estudiante: ");
                nombre = Console.ReadLine();

                Console.WriteLine("Ingresa la primera nota: ");
                n1 = double.Parse(Console.ReadLine());
                Console.WriteLine("Ingresa la segunda nota: ");
                n2 = double.Parse(Console.ReadLine());
                Console.WriteLine("Ingresa la tercera nota: ");
                n3 = double.Parse(Console.ReadLine());
                Console.WriteLine("Ingresa la cuarta nota: ");
                n4 = double.Parse(Console.ReadLine());

                sp = (n1 + n2 + n3 + n4);
                promedio = sp / 4;

                if (promedio >= 70)
                {
                    estatus = "Aprobado";
                }

                else
                {
                    estatus = "Reprobado";
                }
                cuerpoTabla += string.Format("{0,-20} {1,-8} {2,-8} {3,-8} {4,-8} {5,-10} {6,-10}\n",
                                            nombre, n1, n2, n3, n4, promedio, estatus);
            }

            Console.Clear();
            string cabecera = string.Format("{0,-20} {1,-8} {2,-8} {3,-8} {4,-8} {5,-10} {6,-10}",
                                           "Estudiante", "Nota 1", "Nota 2", "Nota 3", "Nota 4", "Promedio", "Estatus");

            Console.WriteLine(cabecera);
            Console.WriteLine(new string('-', cabecera.Length));
            Console.Write(cuerpoTabla);
        }
        }
    }

