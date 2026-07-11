using System;

namespace RegistroComputadorasMEspana
{
    /// <summary>
    /// Representa un equipo de cómputo registrado en el sistema.
    /// </summary>
    public class Computadora
    {
        public string Codigo { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Serie { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public decimal Costo { get; set; }
        public string Observaciones { get; set; } = string.Empty;
    }
}