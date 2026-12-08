namespace MauiApp05.Models
{
    public class Bonche
    {
        public int Id { get; set; }
        public int CajaId { get; set; }
        public int VariedadId { get; set; }
        public string Bloque { get; set; }
        public string Cosechador { get; set; }
        public int Tallos { get; set; }
        public double LongitudCm { get; set; }
        public bool Rechazado { get; set; }
        public string CausaRechazo { get; set; }
    }
}
