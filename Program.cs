Dictionary<int, string> productos = new Dictionary<int, string>();
int opcion;


do
{
    Console.WriteLine("\n1 Agregar");
    Console.WriteLine("2 Modificar");
    Console.WriteLine("3 Eliminar");
    Console.WriteLine("4 Mostrar");
    Console.WriteLine("0 Salir");
    Console.WriteLine("Opcion: ");
    opcion = int.Parse(Console.ReadLine());

    switch (opcion)
    {
        case 1:
            Console.WriteLine("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Producto: ");
            string producto = Console.ReadLine();
            productos.Add(id, producto);
            break;

        case 2:
            Console.WriteLine("ID a modificar: ");
            id = int.Parse(Console.ReadLine());
            Console.WriteLine("NUEVO PRODUCTO: ");
            producto = Console.ReadLine();
            productos[id] = producto;
            break;

        case 3:
            Console.WriteLine("ID a eliminar: ");
            id = int.Parse(Console.ReadLine());
            productos.Remove(id);
            break;

        case 4:
            foreach (var item in productos)
            { 
             Console.WriteLine(item); 
            }
            break;

        case 0:
            Console.WriteLine("SALIENDO...");

            break;

        default:
            Console.WriteLine("VALOR INVALIDO");
            break;

    }

}while (opcion !=0);