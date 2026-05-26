using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace TiendaBasica
{
    public class ProductoDatos
    {
        public static List<Producto> Listar()
        {
            List<Producto> lista = new List<Producto>();

            MySqlConnection con = ConexionBD.conectar();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "select id_producto,nombre_producto,descripcion,precio,stock_actual,stock_minimo,imagen,id_categoria from producto order by id_categoria,id_producto", con);

            MySqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Producto p = new Producto();
                p.id_producto = Convert.ToInt32(r["id_producto"]);
                p.nombre_producto = r["nombre_producto"].ToString();
                p.descripcion = r["descripcion"].ToString();
                p.precio = Convert.ToDecimal(r["precio"]);
                p.stock_actual = Convert.ToInt32(r["stock_actual"]);
                p.stock_minimo = Convert.ToInt32(r["stock_minimo"]);
                p.imagen = r["imagen"].ToString();
                p.id_categoria = Convert.ToInt32(r["id_categoria"]);
                lista.Add(p);
            }

            r.Close();
            con.Close();
            return lista;
        }

        public static Producto Buscar(int id)
        {
            MySqlConnection con = ConexionBD.conectar();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "select id_producto,nombre_producto,descripcion,precio,stock_actual,stock_minimo,imagen,id_categoria from producto where id_producto=@id", con);

            cmd.Parameters.AddWithValue("@id", id);

            MySqlDataReader r = cmd.ExecuteReader();

            Producto p = null;

            if (r.Read())
            {
                p = new Producto();
                p.id_producto = Convert.ToInt32(r["id_producto"]);
                p.nombre_producto = r["nombre_producto"].ToString();
                p.descripcion = r["descripcion"].ToString();
                p.precio = Convert.ToDecimal(r["precio"]);
                p.stock_actual = Convert.ToInt32(r["stock_actual"]);
                p.stock_minimo = Convert.ToInt32(r["stock_minimo"]);
                p.imagen = r["imagen"].ToString();
                p.id_categoria = Convert.ToInt32(r["id_categoria"]);
            }

            r.Close();
            con.Close();
            return p;
        }

        public static void Agregar(string nombre, decimal precio, int stock, string imagen, int categoria)
        {
            MySqlConnection con = ConexionBD.conectar();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "insert into producto(nombre_producto,descripcion,precio,stock_actual,stock_minimo,imagen,id_categoria) values(@n,'Producto agregado',@p,@s,1,@img,@cat)", con);

            cmd.Parameters.AddWithValue("@n", nombre);
            cmd.Parameters.AddWithValue("@p", precio);
            cmd.Parameters.AddWithValue("@s", stock);
            cmd.Parameters.AddWithValue("@img", imagen);
            cmd.Parameters.AddWithValue("@cat", categoria);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        public static void Editar(int id, string nombre, decimal precio, int stock, string imagen, int categoria)
        {
            MySqlConnection con = ConexionBD.conectar();
            con.Open();

            MySqlCommand cmd = new MySqlCommand(
                "update producto set nombre_producto=@n,precio=@p,stock_actual=@s,imagen=@img,id_categoria=@cat where id_producto=@id", con);

            cmd.Parameters.AddWithValue("@n", nombre);
            cmd.Parameters.AddWithValue("@p", precio);
            cmd.Parameters.AddWithValue("@s", stock);
            cmd.Parameters.AddWithValue("@img", imagen);
            cmd.Parameters.AddWithValue("@cat", categoria);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            con.Close();
        }

        public static bool Eliminar(int id, out string mensaje)
        {
            mensaje = "";

            try
            {
                MySqlConnection con = ConexionBD.conectar();
                con.Open();

                MySqlCommand cmd = new MySqlCommand("delete from producto where id_producto=@id", con);
                cmd.Parameters.AddWithValue("@id", id);

                int filas = cmd.ExecuteNonQuery();
                con.Close();

                if (filas == 0)
                {
                    mensaje = "No existe ese producto.";
                    return false;
                }

                return true;
            }
            catch
            {
                mensaje = "No se puede eliminar porque el producto ya tiene pedidos registrados.";
                return false;
            }
        }
    }
}
