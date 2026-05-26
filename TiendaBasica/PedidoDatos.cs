using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace TiendaBasica
{
    public class PedidoDatos
    {
        public static bool Guardar(int idUsuario, List<ProductoCarrito> carrito, string calle, string numero, string colonia, string ciudad, string estado, string cp, out string mensaje)
        {
            mensaje = "";

            MySqlConnection con = ConexionBD.conectar();
            con.Open();
            MySqlTransaction tr = con.BeginTransaction();

            try
            {
                decimal total = 0;

                for (int i = 0; i < carrito.Count; i++)
                {
                    total += carrito[i].subtotal();
                }

                MySqlCommand dir = new MySqlCommand(
                    "insert into direccion(calle,numero,colonia,ciudad,estado,codigo_postal,id_usuario) values(@calle,@numero,@colonia,@ciudad,@estado,@cp,@usuario)", con, tr);

                dir.Parameters.AddWithValue("@calle", calle);
                dir.Parameters.AddWithValue("@numero", numero);
                dir.Parameters.AddWithValue("@colonia", colonia);
                dir.Parameters.AddWithValue("@ciudad", ciudad);
                dir.Parameters.AddWithValue("@estado", estado);
                dir.Parameters.AddWithValue("@cp", cp);
                dir.Parameters.AddWithValue("@usuario", idUsuario);
                dir.ExecuteNonQuery();

                int idDireccion = Convert.ToInt32(dir.LastInsertedId);

                MySqlCommand pedido = new MySqlCommand(
                    "insert into pedido(fecha_pedido,estado_pedido,total,id_usuario,id_direccion) values(curdate(),'confirmado',@total,@usuario,@direccion)", con, tr);

                pedido.Parameters.AddWithValue("@total", total);
                pedido.Parameters.AddWithValue("@usuario", idUsuario);
                pedido.Parameters.AddWithValue("@direccion", idDireccion);
                pedido.ExecuteNonQuery();

                int idPedido = Convert.ToInt32(pedido.LastInsertedId);

                for (int i = 0; i < carrito.Count; i++)
                {
                    MySqlCommand revisar = new MySqlCommand(
                        "select stock_actual from producto where id_producto=@id for update", con, tr);

                    revisar.Parameters.AddWithValue("@id", carrito[i].id_producto);

                    object stockObj = revisar.ExecuteScalar();

                    if (stockObj == null)
                    {
                        tr.Rollback();
                        con.Close();
                        mensaje = "Uno de los productos ya no existe.";
                        return false;
                    }

                    int stock = Convert.ToInt32(stockObj);

                    if (stock < carrito[i].cantidad)
                    {
                        tr.Rollback();
                        con.Close();
                        mensaje = "No hay stock suficiente de " + carrito[i].nombre + ".";
                        return false;
                    }

                    MySqlCommand item = new MySqlCommand(
                        "insert into item_pedido(cantidad,precio_unitario,subtotal,id_pedido,id_producto,talla) values(@cant,@precio,@sub,@pedido,@producto,@talla)", con, tr);

                    item.Parameters.AddWithValue("@cant", carrito[i].cantidad);
                    item.Parameters.AddWithValue("@precio", carrito[i].precio);
                    item.Parameters.AddWithValue("@sub", carrito[i].subtotal());
                    item.Parameters.AddWithValue("@pedido", idPedido);
                    item.Parameters.AddWithValue("@producto", carrito[i].id_producto);
                    item.Parameters.AddWithValue("@talla", carrito[i].talla);
                    item.ExecuteNonQuery();

                    MySqlCommand bajar = new MySqlCommand(
                        "update producto set stock_actual=stock_actual-@cant where id_producto=@id", con, tr);

                    bajar.Parameters.AddWithValue("@cant", carrito[i].cantidad);
                    bajar.Parameters.AddWithValue("@id", carrito[i].id_producto);
                    bajar.ExecuteNonQuery();
                }

                MySqlCommand envio = new MySqlCommand(
                    "insert into envio(metodo_envio,fecha_envio,fecha_entrega,estado_envio,id_pedido) values('normal',curdate(),null,'pendiente',@pedido)", con, tr);

                envio.Parameters.AddWithValue("@pedido", idPedido);
                envio.ExecuteNonQuery();

                tr.Commit();
                con.Close();
                return true;
            }
            catch (Exception ex)
            {
                tr.Rollback();
                con.Close();
                mensaje = "No se pudo guardar el pedido: " + ex.Message;
                return false;
            }
        }
    }
}
