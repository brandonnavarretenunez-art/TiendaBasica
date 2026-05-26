namespace TiendaBasica
{
    public class ProductoCarrito
    {
        public int id_producto;
        public string nombre;
        public string talla;
        public decimal precio;
        public int cantidad;

        public decimal subtotal()
        {
            return precio * cantidad;
        }
    }
}
