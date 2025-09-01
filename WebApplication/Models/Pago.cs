namespace ClientesHub.API.Models
{
    public class Pago
    {
        public int id { get; set; }
        public DateTime fechaPago { get; set; }
        public decimal monto { get; set; }
        public decimal montoPendiente { get; set; }
        public  int proyectoID { get; set; }
        public Proyecto proyecto { get; set; }
    }
}
