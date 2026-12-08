namespace MauiApp05.Models
{
    public class Caja
    {
        public int Id { get; set; }
        public string Cliente { get; set; }
        public string TipoCaja { get; set; } // QB maximo 4, HB maximo 8
        public string CodigoEtiqueta { get; set; }
        public string Estado { get; set; } //armado/cerrada
        public string FechaCierre { get; set; }
        public string MotivoReapertura { get; set; }
    }
}
