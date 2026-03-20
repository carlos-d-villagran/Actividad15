static void continuar()
{
    Console.WriteLine("Pulse cualquier tecla para continuar");
    Console.ReadKey();
}
int opcion;
bool mensaje = false;
Dictionary<int, Producto> productos = new Dictionary<int, Producto>();
do
{
    Console.Clear();
    Console.WriteLine("1. Agregar producto");
    Console.WriteLine("2. Modificar producto");
    Console.WriteLine("3. Eliminar producto");
    Console.WriteLine("4. Buscar producto");
    Console.WriteLine("5. Mostrar todos los productos");
    Console.WriteLine("6. Registrar venta");
    Console.WriteLine("0. Salir");
    Console.Write("\nSeleccione una opción: ");
    if(int.TryParse(Console.ReadLine(), out opcion))
    {
        switch (opcion)
        {
            case 1:
                Console.Clear();
                Console.WriteLine("Cuantos productos desea ingresa: ");
                if(int.TryParse(Console.ReadLine(), out int n))
                {
                    for (int i = 1; i <= 0; i++)
                    {
                        Producto p = new Producto();
                        do
                        {
                            Console.WriteLine("\nProducto " + i + " :");
                            Console.Write("\nIngrese el código: ");
                            int codigo = int.Parse(Console.ReadLine());
                            p.Codigo = codigo;
                            Console.Write("\nIngrese el nombre: ");
                            string nombre = Console.ReadLine();
                            p.Nombre = nombre;
                            Console.Write("\nIngrese el precio: ");
                            double precio = double.Parse(Console.ReadLine());
                            p.Precio = precio;
                            Console.Write("\nIngrese las cantidad: ");
                            int cantidad = int.Parse(Console.ReadLine());
                            p.CantidadEnExistencia = cantidad;
                            productos.Add(codigo, p);
                            if (!productos.ContainsKey(codigo))
                            {
                                break;
                            }
                        }
                        while (true);
                    }
                }
                else
                {
                    Console.WriteLine("Error, debe ingresar un número");
                }
                continuar();
                break;
                case 2:
                Console.Clear();
                if(mensaje)
                {

                }
                else
                {
                    Console.WriteLine("No hay productos para modificar");
                }
                continuar();
                break;
                case 3:
                Console.Clear();
                if (mensaje)
                {

                }
                else
                {
                    Console.WriteLine("No hay productos para eliminar");
                }
                continuar();
                break;
                case 4:
                Console.Clear();
                if (mensaje)
                {

                }
                else
                {
                    Console.WriteLine("No hay productos para buscar");
                }
                continuar();
                break;
                case 5:
                Console.Clear();
                if (mensaje)
                {

                }
                else
                {
                    Console.WriteLine("No hay productos para mostrar");
                }
                continuar();
                break;
                case 6:
                Console.Clear();
                if (mensaje)
                {

                }
                else
                {
                    Console.WriteLine("No hay productos para vender");
                }
                continuar();
                break;
            case 0: 
                Console.Clear();
                Console.WriteLine("Saliendo del programa");
                break;
            default:
                Console.WriteLine("Ha ingresado una opcion inválda");
                continuar();
                break;
        }
    }
    else
    {
        Console.WriteLine("Error. Debe ingresar un número");
        continuar();
    }
}
while (opcion != 0);
class Producto
{
    public int Codigo;
    public string Nombre;
    public double Precio;
    public int CantidadEnExistencia;
    public void MostrarInformacion()
    {
        Console.WriteLine($"Código: {Codigo} | Nombre: {Nombre} | Precio: {Precio} | Existencias: {CantidadEnExistencia} | Valor total: {ValorTotal():F2}");
    }
    public double ValorTotal()
    {
        return Precio * CantidadEnExistencia;
    }
}