namespace FerreteriaCristina.Models
{
    public class Producto()
    {
        //Propiedades
        public int IdProducto {get; set;}
        public string? Nombre {get; set;}
        public string? Descripcion {get; set;}
        public decimal Precio {get; set;}
        public int Stock {get; set;}
    }
}