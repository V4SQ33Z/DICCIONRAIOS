namespace DICCIONRAIOS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            Dictionary <int,(string,double,string,string)> productos= new Dictionary<int,(string,double,string,string)>();
            do
            {
                string pulso;
                Console.WriteLine("1-AGREGAR");
                Console.WriteLine("2-MODIFICAR");
                Console.WriteLine("3-ELIMINAR");
                Console.WriteLine("4-MOSTRAR");
                Console.WriteLine("0-SALIR");
                Console.Write("OPCION: ");
                opcion = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (opcion)
                {
                    case 1://agregar
                        Console.WriteLine("CODIGO: ");
                        int codigo = int.Parse(Console.ReadLine());
                        Console.WriteLine("NOMBRE: ");
                        string nombre = Console.ReadLine();
                        Console.WriteLine("PRECIO: ");
                        double precio = double.Parse(Console.ReadLine());
                        Console.WriteLine("MARCA: ");
                        string marca = Console.ReadLine();
                        Console.WriteLine("CATEGORIA: ");
                        string categoria = Console.ReadLine();
                        productos.Add(codigo, (nombre, precio, marca, categoria));
                        Console.WriteLine("PRODUCTO AGRAGADO CON EXITO: PRESIONE UNA TECLA PARA REGRESAR AL MENU PRINCIPAL");
                        pulso= Console.ReadLine();
                        Console.Clear();

                        break;

                    case 2://modificar
                        Console.WriteLine("CODIGO: ");
                        codigo= int.Parse(Console.ReadLine());
                        Console.WriteLine("NU3VO CODIGO: ");
                        nombre = Console.ReadLine();
                        productos[codigo] = nombre;
                        Console.WriteLine("DATOS ACTUALIZADOS: PRESIONE UNA TECL APARA REGRESAR");
                        pulso=Console.ReadLine();
                        break;

                    case 3://eliminar
                        break;

                    case 4://mostrar
                        break;

                    default:
                        break;
                }
            } while (opcion != 0);
        }
    }
}
