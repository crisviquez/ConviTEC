using System;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;

namespace ConviTEC.Grado
{
    public class ParadaEntrega
    {
        public string Destino { get; private set; }
        public int MinutosDesdeUbicacionAnterior { get; private set; }
        public int MinutosAcumulados { get; internal set; }
        public ListaDinamica<Pedido> Pedidos { get; private set; }
        public ListaDinamica<string> Camino { get; private set; }

        internal ParadaEntrega(string destino, int minutos, ListaDinamica<string> camino)
        {
            Destino = destino;
            MinutosDesdeUbicacionAnterior = minutos;
            MinutosAcumulados = minutos;
            Camino = camino;
            Pedidos = new ListaDinamica<Pedido>();
        }
    }

    public class ResultadoPlanEntrega
    {
        public ListaDinamica<ParadaEntrega> Paradas { get; private set; }
        public ListaDinamica<Pedido> PedidosInalcanzables { get; private set; }
        public int TiempoTotal { get; internal set; }

        internal ResultadoPlanEntrega()
        {
            Paradas = new ListaDinamica<ParadaEntrega>();
            PedidosInalcanzables = new ListaDinamica<Pedido>();
            TiempoTotal = 0;
        }
    }

    // Selecciona el destino pendiente más cercano y vuelve a ejecutar Dijkstra tras cada parada.
    // No garantiza el recorrido global más corto (es un algoritmo voraz), tal como pide el enunciado.
    public class PlanificadorEntregas
    {
        private Grafo grafo;

        public PlanificadorEntregas(Grafo grafo)
        {
            if (grafo == null)
            {
                throw new ArgumentNullException("grafo");
            }
            this.grafo = grafo;
        }

        // Un solo paso: Dijkstra desde la ubicación actual y elige el destino pendiente más cercano.
        // Todos los pedidos con ese mismo destino se agrupan en la parada.
        // Devuelve null si no queda ningún pedido alcanzable.
        public ParadaEntrega CalcularSiguienteParada(string ubicacionActual, ListaDinamica<Pedido> pendientes)
        {
            if (pendientes == null)
            {
                throw new ArgumentNullException("pendientes");
            }
            if (pendientes.EstaVacia() == true)
            {
                return null;
            }

            ResultadoDijkstra rutas = grafo.Dijkstra(ubicacionActual);
            int mejorIndice = -1;
            int menorTiempo = int.MaxValue;
            for (int i = 0; i < pendientes.Cantidad; i++)
            {
                Pedido pedido = pendientes.Obtener(i);
                int tiempo = rutas.ObtenerDistancia(pedido.CodigoDestino);
                if (tiempo >= 0 && tiempo < menorTiempo)
                {
                    menorTiempo = tiempo;
                    mejorIndice = i;
                }
            }

            if (mejorIndice < 0)
            {
                return null;
            }

            string destinoElegido = pendientes.Obtener(mejorIndice).CodigoDestino;
            int indiceDestino = grafo.ObtenerIndice(destinoElegido);
            string destinoOficial = grafo.ObtenerVertice(indiceDestino);

            ParadaEntrega parada = new ParadaEntrega(destinoOficial, menorTiempo, rutas.ObtenerCamino(destinoOficial));
            for (int i = 0; i < pendientes.Cantidad; i++)
            {
                Pedido pedido = pendientes.Obtener(i);
                if (grafo.BuscarIndice(pedido.CodigoDestino) == indiceDestino)
                {
                    parada.Pedidos.Agregar(pedido);
                }
            }
            return parada;
        }

        // Simula el recorrido completo sin modificar los pedidos (sirve para mostrar el plan).
        public ResultadoPlanEntrega Planificar(string sedeOrigen, ListaDinamica<Pedido> pedidosPendientes)
        {
            if (pedidosPendientes == null)
            {
                throw new ArgumentNullException("pedidosPendientes");
            }

            ResultadoPlanEntrega resultado = new ResultadoPlanEntrega();
            ListaDinamica<Pedido> restantes = new ListaDinamica<Pedido>();
            for (int i = 0; i < pedidosPendientes.Cantidad; i++)
            {
                restantes.Agregar(pedidosPendientes.Obtener(i));
            }

            string ubicacionActual = grafo.ObtenerNombreOficial(sedeOrigen);
            while (restantes.Cantidad > 0)
            {
                ParadaEntrega parada = CalcularSiguienteParada(ubicacionActual, restantes);
                if (parada == null)
                {
                    break;
                }

                for (int i = 0; i < parada.Pedidos.Cantidad; i++)
                {
                    int posicion = restantes.BuscarIndice(parada.Pedidos.Obtener(i));
                    if (posicion >= 0)
                    {
                        restantes.EliminarEn(posicion);
                    }
                }

                resultado.TiempoTotal += parada.MinutosDesdeUbicacionAnterior;
                parada.MinutosAcumulados = resultado.TiempoTotal;
                resultado.Paradas.Agregar(parada);
                ubicacionActual = parada.Destino;
            }

            for (int i = 0; i < restantes.Cantidad; i++)
            {
                resultado.PedidosInalcanzables.Agregar(restantes.Obtener(i));
            }
            return resultado;
        }
    }
}
