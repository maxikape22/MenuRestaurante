namespace MenuRestaurante_Iefi.Services
{
    public class Venta
    {
        public DateTime Fecha { get; set; } = DateTime.Now;
        public decimal Monto { get; set; }
    }

    public class VentaService
    {
        private readonly List<Venta> _ventas = new();

        public void RegistrarVenta(decimal monto)
        {
            _ventas.Add(new Venta { Monto = monto });
        }

        public List<Venta> ObtenerVentas() => _ventas;

        public decimal ObtenerTotalVentas() => _ventas.Sum(v => v.Monto);

        public decimal CalcularImpuesto() => ObtenerTotalVentas() * 0.18m;

        public decimal CalcularTotalNeto() => ObtenerTotalVentas() - CalcularImpuesto();
    }
}
