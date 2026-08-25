using System.Diagnostics;
using Ferreteria.Data;
using FerreteriaCristina.Service;
using FerreteriaCristina.Services;

try
{
    //Objeto de la clase conexion
    ConexionDB conexiondb = new ConexionDB();
    using var conexion = conexiondb.ObtenerConexion();
    Console.WriteLine("Intentando conectar a PostgreSQL");

    conexion.Open(); 
    Console.WriteLine("Conexion Exitosa");
    Console.WriteLine($"Base de datos: {conexion.Database}");
}
catch (Exception e)
{
    Console.WriteLine("No se pudo conectar a PostgreSQL");
    Console.WriteLine($"Error: {e.Message}");
    throw;
}

ProductoService productoService =new ProductoService();
VentaService ventaService= new VentaService();

while (true)
{
    Console.WriteLine("*----- FERRETERIA CRISTINA -----*");
    Console.WriteLine("1. Ver Productos");
    Console.WriteLine("2. Registrar la venta");
    Console.WriteLine("3. Salir");
    Console.WriteLine("Seleccione una opcion. ");
    string opcion = Console.ReadLine()!;
    
    //Opcion para ver productos
    Console.Clear();
    if (opcion=="1")
    {
        Console.WriteLine("*----- Productos -----*");
        var productos = productoService.ObtenerProductos();
            foreach (var producto in productos)
            {
                Console.WriteLine($"ID Producto: {producto.IdProducto} | " + 
                $"Nombre: {producto.Nombre} | " + 
                $"Precio: ${producto.Precio:f2} | " + 
                $"Stock: {producto.Stock} | " + 
                $"Descripcion: {producto.Descripcion}");
                Console.WriteLine();
                Console.WriteLine("Presione ENTER para continuar");
                Console.WriteLine();
            }
    }
    else if (opcion =="2")
    {
        Console.Clear();
        Console.WriteLine("*----- Registrar venta -----*");
        var productos = productoService.ObtenerProductos();
        foreach (var producto in productos)
            {
                Console.WriteLine($"ID Producto: {producto.IdProducto} | " + 
                $"Nombre: {producto.Nombre} | " + 
                $"Precio: ${producto.Precio:f2} | " + 
                $"Stock: {producto.Stock} | ");
                Console.WriteLine();
                Console.WriteLine("Ingrese el ID del producto");
                int idproducto =Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Ingrese la cantidad del producto");
                int cantidad =Convert.ToInt32(Console.ReadLine());

                try
                {
                    ventaService.RegistrarVenta(idproducto,cantidad);
                }
                catch (Exception ex)
                {
                    Console.WriteLine();
                    Console.WriteLine("Error: " + ex.Message);
                    throw;
                }
                Console.WriteLine();
                Console.WriteLine("Presione ENTER para continuar");
                Console.WriteLine();
            }
    }
    else if (opcion=="3")
    {
        break;
    }
    else
    {
        Console.WriteLine("Opcion no valida");
        Console.ReadLine();
    }

}
