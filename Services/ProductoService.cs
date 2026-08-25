using Npgsql;
using Ferreteria.Data;
using FerreteriaCristina.Models;

namespace FerreteriaCristina.Service
{
    public class ProductoService
    {
        private readonly ConexionDB conexion = new ConexionDB();
        public List<Producto> ObtenerProductos()
        {
            List<Producto> productos = new List<Producto>();

            using var conn = conexion.ObtenerConexion();
            conn.Open();

            string sql = "SELECT * FROM productos ORDER BY id_producto";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                productos.Add(new Producto
                {
                    IdProducto = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Descripcion= reader.GetString(2),
                    Precio=reader.GetDecimal(3),
                    Stock=reader.GetInt32(4)

                });
            }
            return productos;   
        }

        public Producto ObtenerProducto(int idproducto)
        {
            using var conn = conexion.ObtenerConexion();
            conn.Open();
            string sql = @"SELECT id_producto, nombre, descripcion, precio, stock FROM productos WHERE id_producto=@id";
            using var cmd = new NpgsqlCommand(sql,conn);
            cmd.Parameters.AddWithValue("@id", idproducto);
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Producto
                {
                    IdProducto = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Descripcion= reader.GetString(2),
                    Precio=reader.GetDecimal(3),
                    Stock=reader.GetInt32(4)
                };
            }
            return null!;
        }
        

    }
}