namespace ClientesHub.API.Models
{
    public class Tecnologia
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public List<Proyecto> Proyecto { get; set; }
    }
}

