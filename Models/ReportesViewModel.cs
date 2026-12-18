namespace PrimeVideoWeb.Models;

public class ReportesViewModel
{
    public List<ReporteTipo> Distribucion { get; set; } = new();
    public List<ReporteAnio> TopAnios { get; set; } = new();
    public int Total { get; set; }
}

public class ReporteTipo
{
    public string Tipo { get; set; } = "";
    public int Cantidad { get; set; }
}

public class ReporteAnio
{
    public short Anio { get; set; }
    public int Cantidad { get; set; }
    public int Peliculas { get; set; }
    public int Series { get; set; }
}