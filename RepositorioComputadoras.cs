using System.Collections.Generic;
using System.Linq;

namespace RegistroComputadorasMEspana
{
    /// <summary>
    /// Repositorio en memoria (List) para almacenar y gestionar Computadoras.
    /// Nota: al cerrar el programa, los datos se pierden (no hay persistencia en disco).
    /// </summary>
    public static class RepositorioComputadoras
    {
        public static List<Computadora> Lista = new List<Computadora>();

        public static void Agregar(Computadora computadora)
        {
            Lista.Add(computadora);
        }

        public static bool ExisteCodigo(string codigo)
        {
            return Lista.Any(c => c.Codigo.Equals(codigo, System.StringComparison.OrdinalIgnoreCase));
        }

        public static Computadora BuscarPorCodigo(string codigo)
        {
            return Lista.FirstOrDefault(c => c.Codigo.Equals(codigo, System.StringComparison.OrdinalIgnoreCase));
        }

        public static bool Actualizar(string codigo, Computadora datosActualizados)
        {
            Computadora existente = BuscarPorCodigo(codigo);

            if (existente == null)
                return false;

            existente.Cliente = datosActualizados.Cliente;
            existente.Telefono = datosActualizados.Telefono;
            existente.Marca = datosActualizados.Marca;
            existente.Modelo = datosActualizados.Modelo;
            existente.Serie = datosActualizados.Serie;
            existente.FechaIngreso = datosActualizados.FechaIngreso;
            existente.Tipo = datosActualizados.Tipo;
            existente.Estado = datosActualizados.Estado;
            existente.Costo = datosActualizados.Costo;
            existente.Observaciones = datosActualizados.Observaciones;

            return true;
        }

        public static bool Eliminar(string codigo)
        {
            Computadora existente = BuscarPorCodigo(codigo);

            if (existente == null)
                return false;

            Lista.Remove(existente);
            return true;
        }
    }
}