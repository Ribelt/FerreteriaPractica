using Npgsql;
using Ferreteria.Data;
using FerreteriaCristina.Models;

namespace FerreteriaCristina.Services
{
    public class VentaService
    {
        private readonly ConexionDB conexion = new ConexionDB();

        public void RegistrarVenta(int idproducto, int cantidad)
        {
            using var conn = conexion.ObtenerConexion();
            conn.Open();

            using var transaccion = conn.BeginTransaction();



            try
            {
                //Obtener producto
                string sqlProducto =@"SELECT precio, stock FROM productos WHERE id_producto = @id";
                using var cmdProducto = new NpgsqlCommand(sqlProducto,conn,transaccion);

                cmdProducto.Parameters.AddWithValue("@id", idproducto);

                using var reader = cmdProducto.ExecuteReader();

                if (!reader.Read())
                {
                    throw new Exception("ID no encontrado. El producto no existe");
                }
                decimal precio = reader.GetDecimal(0);
                int stock = reader.GetInt32(1);
                reader.Close();
                if (cantidad <=0)
                {
                    throw new Exception("La cantidad debe ser mayor a 0");
                }
                if (cantidad>stock)
                {
                    throw new Exception("No hay suficientes productos en existencia");
                }
                //Calcular total
                decimal Total = precio * cantidad;

                string sqlVenta=@"INSERT INTO ventas(fecha, total) VALUES (CURRENT_TIMESTAMP, @total) RETURNING id_ventas";

                using var cmdVenta= new NpgsqlCommand(sqlVenta,conn,transaccion);
                cmdVenta.Parameters.AddWithValue("@total", Total);
                //Probar -Quitar
                int id_ventas= Convert.ToInt32(cmdVenta.ExecuteScalar());

                //Crear detalle de venta
                string sqlDetalle = @"INSERT INTO detalle_venta(id_venta, id_producto, cantidad, precio_unitario) VALUES (@venta, @producto, @cantidad, @precio_unitario)";
                using var cmdDetalle = new NpgsqlCommand(sqlDetalle,conn,transaccion);
                cmdDetalle.Parameters.AddWithValue("@venta",id_ventas);
                cmdDetalle.Parameters.AddWithValue("@producto",idproducto);
                cmdDetalle.Parameters.AddWithValue("@cantidad",cantidad);
                cmdDetalle.Parameters.AddWithValue("@precio_unitario",precio);
                
                //Quitar despues como prueba
                cmdDetalle.ExecuteNonQuery();

                //actualizar stock
                string sqlStock = @"UPDATE productos SET stock = stock - @cantidad WHERE id_producto = @producto";
                using var cmdStock = new NpgsqlCommand(sqlStock,conn,transaccion);
                cmdStock.Parameters.AddWithValue("@cantidad", cantidad);
                cmdStock.Parameters.AddWithValue("@producto", idproducto);

                cmdStock.ExecuteNonQuery();

                //Registrar Movimiento Stock
                string sqlMovimiento = @"INSERT INTO movimiento_stock(id_producto, tipo_movimiento, cantidad, fecha, motivo) VALUES(@producto, 'SALIDA', @cantidad, CURRENT_TIMESTAMP, 'venta de producto')";
                using var cmdMovimiento = new NpgsqlCommand(sqlMovimiento,conn,transaccion); 
                cmdMovimiento.Parameters.AddWithValue("@producto", idproducto);
                cmdMovimiento.Parameters.AddWithValue("@cantidad", cantidad );
                cmdMovimiento.ExecuteNonQuery();

                //confirmar todo
                transaccion.Commit();
                Console.WriteLine();
                Console.WriteLine("Venta registrada correctamente");
                Console.WriteLine($"Numero de registro: {id_ventas}");
                Console.WriteLine($"Total: ${Total}");
            }
            catch
            {
                //Rollback: "vuelve atras" no guarda datos
                transaccion.Rollback();
                throw;
            }
        }
    }
}