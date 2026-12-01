using System;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;

namespace ConviTEC.Grado
{
    // Maneja las salidas del vehículo de una sede:
    // 1. Inicia en la sede.  2. Dijkstra desde la ubicación actual.  3. Elige el destino más cercano.
    // 4. Entrega y cambia la ubicación.  5. Repite.  6. Al no quedar destinos alcanzables registra el tiempo total.
    // El tiempo de traslado de cada pedido es el tiempo acumulado del recorrido al llegar a su destino.
    public class GestorRecorridos
    {
        public const string SalidaManana = "11:00";
        public const string SalidaTarde = "15:00";

        private SedeLocal sede;
        private Grafo grafo;
        private PlanificadorEntregas planificador;
        private string ubicacionSede;
        private ListaDinamica<RecorridoEntrega> recorridos;

        public GestorRecorridos(SedeLocal sede, Grafo grafo, string ubicacionSede, ListaDinamica<RecorridoEntrega> recorridosGuardados)
        {
            if (sede == null)
            {
                throw new ArgumentNullException("sede");
            }
            if (grafo == null)
            {
                throw new ArgumentNullException("grafo");
            }
            this.sede = sede;
            this.grafo = grafo;
            this.planificador = new PlanificadorEntregas(grafo);
            this.ubicacionSede = grafo.ObtenerNombreOficial(ubicacionSede);
            recorridos = new ListaDinamica<RecorridoEntrega>();
            if (recorridosGuardados != null)
            {
                for (int i = 0; i < recorridosGuardados.Cantidad; i++)
                {
                    recorridos.Agregar(recorridosGuardados.Obtener(i));
                }
            }
        }

        public string UbicacionSede
        {
            get { return ubicacionSede; }
        }

        // Devuelve null si no hay un recorrido en curso.
        public RecorridoEntrega RecorridoActual
        {
            get
            {
                if (recorridos.EstaVacia() == true)
                {
                    return null;
                }
                RecorridoEntrega ultimo = recorridos.Obtener(recorridos.Cantidad - 1);
                if (ultimo.Estado == EstadoRecorrido.EnCurso)
                {
                    return ultimo;
                }
                return null;
            }
        }

        public string UbicacionActual
        {
            get
            {
                RecorridoEntrega actual = RecorridoActual;
                if (actual == null)
                {
                    return ubicacionSede;
                }
                return actual.UbicacionActual;
            }
        }

        public ListaDinamica<RecorridoEntrega> ObtenerRecorridos()
        {
            ListaDinamica<RecorridoEntrega> copia = new ListaDinamica<RecorridoEntrega>();
            for (int i = 0; i < recorridos.Cantidad; i++)
            {
                copia.Agregar(recorridos.Obtener(i));
            }
            return copia;
        }

        // La siguiente salida programada según la hora: 11:00 a.m. o 3:00 p. m.
        public static string ProximaSalida(DateTime ahora)
        {
            if (ahora.Hour < 11)
            {
                return SalidaManana;
            }
            if (ahora.Hour < 15)
            {
                return SalidaTarde;
            }
            return SalidaManana + " (mañana)";
        }

        // Plan completo desde la sede, sin entregar nada (vista previa).
        public ResultadoPlanEntrega PlanCompleto()
        {
            return planificador.Planificar(UbicacionActual, sede.Pedidos.ObtenerPendientes());
        }

        // Siguiente punto de entrega desde la ubicación actual. Devuelve null si no hay pendientes alcanzables.
        public ParadaEntrega CalcularSiguiente()
        {
            return planificador.CalcularSiguienteParada(UbicacionActual, sede.Pedidos.ObtenerPendientes());
        }

        public RecorridoEntrega IniciarRecorrido(DateTime ahora)
        {
            if (RecorridoActual != null)
            {
                throw new InvalidOperationException("Ya hay un recorrido en curso. Termínelo antes de iniciar otro.");
            }
            if (sede.Pedidos.CantidadPendientes == 0)
            {
                throw new InvalidOperationException("No hay pedidos pendientes para entregar.");
            }

            string id = sede.Sede.Codigo + "-R" + (recorridos.Cantidad + 1).ToString("D3");
            RecorridoEntrega recorrido = new RecorridoEntrega(id, sede.Sede.Codigo, ProximaSalida(ahora), ubicacionSede, ahora);
            recorridos.Agregar(recorrido);
            return recorrido;
        }

        // Entrega todos los pedidos del destino más cercano y mueve el vehículo ahí.
        // Si después no quedan destinos alcanzables, el recorrido se finaliza solo.
        // Devuelve null (y finaliza) si ya no había nada que entregar.
        public ParadaRealizada EntregarSiguiente(DateTime ahora)
        {
            RecorridoEntrega recorrido = RecorridoActual;
            if (recorrido == null)
            {
                throw new InvalidOperationException("No hay un recorrido en curso. Inicie una salida primero.");
            }

            ParadaEntrega parada = CalcularSiguiente();
            if (parada == null)
            {
                Finalizar(recorrido, ahora);
                return null;
            }

            int acumulado = recorrido.TiempoTotal + parada.MinutosDesdeUbicacionAnterior;
            ParadaRealizada realizada = new ParadaRealizada(parada.Destino, parada.MinutosDesdeUbicacionAnterior, acumulado, ahora);
            for (int i = 0; i < parada.Camino.Cantidad; i++)
            {
                realizada.Camino.Agregar(parada.Camino.Obtener(i));
            }
            for (int i = 0; i < parada.Pedidos.Cantidad; i++)
            {
                Pedido pedido = parada.Pedidos.Obtener(i);
                sede.EntregarPedido(pedido.Id, acumulado);
                realizada.IdsPedidos.Agregar(pedido.Id);
            }

            recorrido.Paradas.Agregar(realizada);
            recorrido.TiempoTotal = acumulado;
            recorrido.UbicacionActual = parada.Destino;

            if (CalcularSiguiente() == null)
            {
                Finalizar(recorrido, ahora);
            }
            return realizada;
        }

        // Termina el recorrido aunque queden pedidos (por ejemplo, para dejarlos a la siguiente salida).
        public RecorridoEntrega FinalizarRecorrido(DateTime ahora)
        {
            RecorridoEntrega recorrido = RecorridoActual;
            if (recorrido == null)
            {
                throw new InvalidOperationException("No hay un recorrido en curso.");
            }
            Finalizar(recorrido, ahora);
            return recorrido;
        }

        private void Finalizar(RecorridoEntrega recorrido, DateTime ahora)
        {
            recorrido.Estado = EstadoRecorrido.Finalizado;
            recorrido.FechaFin = ahora;
        }
    }
}
