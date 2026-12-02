using System;
using ConviTEC.Estructuras;

namespace ConviTEC.Modelo
{
    public enum EstadoRecorrido
    {
        EnCurso,
        Finalizado
    }

    // Una parada ya visitada: destino, tiempos y pedidos que se entregaron ahí.
    public class ParadaRealizada
    {
        public string Destino { get; set; }
        public int Minutos { get; set; }
        public int MinutosAcumulados { get; set; }
        public DateTime Fecha { get; set; }
        public ListaDinamica<string> Camino { get; set; }
        public ListaDinamica<string> IdsPedidos { get; set; }

        public ParadaRealizada(string destino, int minutos, int minutosAcumulados, DateTime fecha)
        {
            Destino = destino;
            Minutos = minutos;
            MinutosAcumulados = minutosAcumulados;
            Fecha = fecha;
            Camino = new ListaDinamica<string>();
            IdsPedidos = new ListaDinamica<string>();
        }
    }

    // Una salida del vehículo de la sede (11:00 o 15:00) con las paradas que hizo.
    public class RecorridoEntrega
    {
        public string Id { get; set; }
        public string CodigoSede { get; set; }
        public string Salida { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EstadoRecorrido Estado { get; set; }
        public string UbicacionInicial { get; set; }
        public string UbicacionActual { get; set; }
        public int TiempoTotal { get; set; }
        public ListaDinamica<ParadaRealizada> Paradas { get; set; }

        public RecorridoEntrega(string id, string codigoSede, string salida, string ubicacionInicial, DateTime fechaInicio)
        {
            Id = id;
            CodigoSede = codigoSede;
            Salida = salida;
            UbicacionInicial = ubicacionInicial;
            UbicacionActual = ubicacionInicial;
            FechaInicio = fechaInicio;
            FechaFin = fechaInicio;
            Estado = EstadoRecorrido.EnCurso;
            TiempoTotal = 0;
            Paradas = new ListaDinamica<ParadaRealizada>();
        }

        public int CantidadPedidosEntregados
        {
            get
            {
                int total = 0;
                for (int i = 0; i < Paradas.Cantidad; i++)
                {
                    total += Paradas.Obtener(i).IdsPedidos.Cantidad;
                }
                return total;
            }
        }
    }
}
