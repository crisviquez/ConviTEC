using System;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;

namespace ConviTEC.Logica
{
    // Pendientes: lista propia (se necesita sacar cualquier pedido cuando Dijkstra lo elige).
    // Historial: lista propia en orden de registro.
    // porId: tabla hash propia para buscar un pedido por su id.
    public class GestorPedidos
    {
        private ListaDinamica<Pedido> pendientes;
        private ListaDinamica<Pedido> historial;
        private TablaHash<Pedido> porId;

        public GestorPedidos()
        {
            pendientes = new ListaDinamica<Pedido>();
            historial = new ListaDinamica<Pedido>();
            porId = new TablaHash<Pedido>();
        }

        public int CantidadPendientes
        {
            get { return pendientes.Cantidad; }
        }

        public int CantidadHistorial
        {
            get { return historial.Cantidad; }
        }

        // Ejemplo: LIB-0001. Es único mientras todos los pedidos se agreguen al gestor.
        public string GenerarId(string codigoSede)
        {
            if (codigoSede == null || codigoSede.Length == 0)
            {
                throw new ArgumentException("El código de sede no puede estar vacío.", "codigoSede");
            }
            int numero = historial.Cantidad + 1;
            return codigoSede + "-" + numero.ToString("D4");
        }

        // Pendiente: va a pendientes e historial. Cancelado o Entregado: solo al historial.
        public void Agregar(Pedido pedido)
        {
            if (pedido == null)
            {
                throw new ArgumentNullException("pedido");
            }
            if (pedido.Id == null || pedido.Id.Length == 0)
            {
                throw new ArgumentException("El pedido necesita un id.", "pedido");
            }
            if (porId.Contiene(pedido.Id) == true)
            {
                throw new InvalidOperationException("Ya existe un pedido con el id: " + pedido.Id);
            }

            historial.Agregar(pedido);
            porId.Insertar(pedido.Id, pedido);
            if (pedido.Estado == EstadoPedido.Pendiente)
            {
                pendientes.Agregar(pedido);
            }
        }

        // Devuelve null si el pedido no existe.
        public Pedido Buscar(string id)
        {
            if (id == null || id.Length == 0)
            {
                return null;
            }
            return porId.Obtener(id);
        }

        public ListaDinamica<Pedido> ObtenerPendientes()
        {
            return CopiarLista(pendientes);
        }

        public ListaDinamica<Pedido> ObtenerPendientesPorDestino(string codigoDestino)
        {
            ListaDinamica<Pedido> resultado = new ListaDinamica<Pedido>();
            for (int i = 0; i < pendientes.Cantidad; i++)
            {
                Pedido pedido = pendientes.Obtener(i);
                if (pedido.CodigoDestino == codigoDestino)
                {
                    resultado.Agregar(pedido);
                }
            }
            return resultado;
        }

        public ListaDinamica<Pedido> ObtenerHistorial()
        {
            return CopiarLista(historial);
        }

        public ListaDinamica<Pedido> ObtenerEntregados()
        {
            ListaDinamica<Pedido> resultado = new ListaDinamica<Pedido>();
            for (int i = 0; i < historial.Cantidad; i++)
            {
                Pedido pedido = historial.Obtener(i);
                if (pedido.Estado == EstadoPedido.Entregado)
                {
                    resultado.Agregar(pedido);
                }
            }
            return resultado;
        }

        public Pedido MarcarEntregado(string idPedido, int tiempoTraslado)
        {
            if (tiempoTraslado < 0)
            {
                throw new ArgumentException("El tiempo de traslado no puede ser negativo.", "tiempoTraslado");
            }
            int posicion = BuscarPosicionPendiente(idPedido);
            if (posicion < 0)
            {
                throw new InvalidOperationException("El pedido no está pendiente: " + idPedido);
            }

            Pedido pedido = pendientes.Obtener(posicion);
            pendientes.EliminarEn(posicion);
            pedido.Estado = EstadoPedido.Entregado;
            pedido.TiempoTraslado = tiempoTraslado;
            return pedido;
        }

        public Pedido Cancelar(string idPedido)
        {
            int posicion = BuscarPosicionPendiente(idPedido);
            if (posicion < 0)
            {
                throw new InvalidOperationException("El pedido no está pendiente: " + idPedido);
            }

            Pedido pedido = pendientes.Obtener(posicion);
            pendientes.EliminarEn(posicion);
            pedido.Estado = EstadoPedido.Cancelado;
            return pedido;
        }

        private int BuscarPosicionPendiente(string idPedido)
        {
            for (int i = 0; i < pendientes.Cantidad; i++)
            {
                if (pendientes.Obtener(i).Id == idPedido)
                {
                    return i;
                }
            }
            return -1;
        }

        private ListaDinamica<Pedido> CopiarLista(ListaDinamica<Pedido> origen)
        {
            ListaDinamica<Pedido> copia = new ListaDinamica<Pedido>();
            for (int i = 0; i < origen.Cantidad; i++)
            {
                copia.Agregar(origen.Obtener(i));
            }
            return copia;
        }
    }
}
