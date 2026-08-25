namespace FerreteriaCristina.Models
{
    public class MovimientoStock
    {
        public int IdMovimiento {get;set;}
        public int IdProducto {get;set;}
        public string? TipoMovimiento {get;set;}
        public int Cantidad {get;set;}
        public DateTime Fecha {get;set;}
        public string? Motivo{get;set;}
    }
}