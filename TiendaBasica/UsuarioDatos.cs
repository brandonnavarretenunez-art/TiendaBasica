using System;
using MySql.Data.MySqlClient;

namespace TiendaBasica
{
    public class UsuarioDatos
    {
        public static bool Login(string correo, string contra, out int idUsuario, out string nombre, out string tipo, out string mensaje)
        {
            idUsuario = 0;
            nombre = "";
            tipo = "";
            mensaje = "";

            try
            {
                MySqlConnection con = ConexionBD.conectar();
                con.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "select id_usuario,nombre,password_usuario,tipo_usuario from usuario where lower(correo)=lower(@correo)", con);

                cmd.Parameters.AddWithValue("@correo", correo);

                MySqlDataReader r = cmd.ExecuteReader();

                if (r.Read())
                {
                    string pass = r["password_usuario"].ToString();

                    if (pass == contra)
                    {
                        idUsuario = Convert.ToInt32(r["id_usuario"]);
                        nombre = r["nombre"].ToString();
                        tipo = r["tipo_usuario"].ToString();
                        r.Close();
                        con.Close();
                        return true;
                    }

                    r.Close();
                    con.Close();
                    mensaje = "Contraseña incorrecta. Revisa tus datos o usa recuperar contraseña.";
                    return false;
                }

                r.Close();
                con.Close();
                mensaje = "No existe una cuenta con ese correo.";
                return false;
            }
            catch
            {
                mensaje = "No se pudo conectar con la base de datos. Revisa XAMPP/MySQL.";
                return false;
            }
        }

        public static bool Crear(string nombre, string correo, string telefono, string pass, int edad, string pregunta, string respuesta, out string mensaje)
        {
            mensaje = "";

            try
            {
                MySqlConnection con = ConexionBD.conectar();
                con.Open();

                MySqlCommand existe = new MySqlCommand("select count(*) from usuario where lower(correo)=lower(@correo)", con);
                existe.Parameters.AddWithValue("@correo", correo);

                if (Convert.ToInt32(existe.ExecuteScalar()) > 0)
                {
                    con.Close();
                    mensaje = "Ese correo ya está registrado.";
                    return false;
                }

                MySqlCommand cmd = new MySqlCommand(
                    "insert into usuario(nombre,correo,telefono,password_usuario,tipo_usuario,edad,pregunta_seguridad,respuesta_seguridad) values(@n,@c,@t,@p,'user',@e,@preg,@resp)", con);

                cmd.Parameters.AddWithValue("@n", nombre);
                cmd.Parameters.AddWithValue("@c", correo);
                cmd.Parameters.AddWithValue("@t", telefono);
                cmd.Parameters.AddWithValue("@p", pass);
                cmd.Parameters.AddWithValue("@e", edad);
                cmd.Parameters.AddWithValue("@preg", pregunta);
                cmd.Parameters.AddWithValue("@resp", respuesta);

                cmd.ExecuteNonQuery();
                con.Close();
                return true;
            }
            catch (Exception ex)
            {
                mensaje = "No se pudo crear la cuenta: " + ex.Message;
                return false;
            }
        }

        public static bool Recuperar(string correo, string pregunta, string respuesta, string nueva, out string mensaje)
        {
            mensaje = "";

            try
            {
                MySqlConnection con = ConexionBD.conectar();
                con.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "select respuesta_seguridad from usuario where lower(correo)=lower(@correo) and pregunta_seguridad=@preg", con);

                cmd.Parameters.AddWithValue("@correo", correo);
                cmd.Parameters.AddWithValue("@preg", pregunta);

                object r = cmd.ExecuteScalar();

                if (r == null)
                {
                    con.Close();
                    mensaje = "Correo o pregunta de seguridad incorrectos.";
                    return false;
                }

                if (r.ToString().Trim().ToLower() != respuesta.Trim().ToLower())
                {
                    con.Close();
                    mensaje = "Respuesta de seguridad incorrecta.";
                    return false;
                }

                MySqlCommand cambiar = new MySqlCommand("update usuario set password_usuario=@p where lower(correo)=lower(@correo)", con);
                cambiar.Parameters.AddWithValue("@p", nueva);
                cambiar.Parameters.AddWithValue("@correo", correo);
                cambiar.ExecuteNonQuery();

                con.Close();
                return true;
            }
            catch
            {
                mensaje = "No se pudo recuperar la contraseña.";
                return false;
            }
        }
    }
}
