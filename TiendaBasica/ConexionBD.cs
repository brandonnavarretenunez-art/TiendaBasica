using MySql.Data.MySqlClient;

namespace TiendaBasica
{
    public class ConexionBD
    {
        public static MySqlConnection conectar()
        {
            return new MySqlConnection("server=localhost;database=carrito_compras;user=root;password=;");
        }
    }
}
