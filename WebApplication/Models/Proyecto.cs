namespace ClientesHub.API.Models
{
    public class Proyecto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public List<Tecnologia> Tecnologias { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal Presupuesto { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public List<Pago> Pagos { get; set; } = new List<Pago>();

    }
}
