using ConviTEC.Estructuras;
using ConviTEC.Grado;
using ConviTEC.Logica;
using ConviTEC.Mensajeria;
using ConviTEC.Modelo;

namespace ConviTEC.Tests
{
    // Una sede completa conectada a un bus en memoria (sin RabbitMQ).
    public class SedeDePrueba
    {
        public SedeLocal Sede { get; private set; }
        public InventarioGlobal Global { get; private set; }
        public TransporteMemoria Transporte { get; private set; }
        public ProcesadorMensajes Procesador { get; private set; }
        public CoordinadorReservasDistribuidas Coordinador { get; private set; }
        public GestorPedidosDistribuidos Pedidos { get; private set; }

        public SedeDePrueba(BusMemoria bus, string codigo, string nombre, string vertice, Grafo grafo)
        {
            Sede = new SedeLocal(new Sede(codigo, nombre));
            Global = new InventarioGlobal();
            Transporte = new TransporteMemoria(bus, codigo);
            Procesador = new ProcesadorMensajes(Sede, Global, Transporte);
            Procesador.EstablecerSedesRed(RedDePrueba.CodigosRed());
            Coordinador = new CoordinadorReservasDistribuidas(Procesador);
            Procesador.Iniciar();
            Pedidos = new GestorPedidosDistribuidos(Sede, Global, grafo, vertice, Procesador, Coordinador, 500);
        }

        public void Registrar(Producto producto, int cantidad)
        {
            Sede.Inventario.RegistrarProducto(producto, cantidad);
            Global.ActualizarDesdeInventario(Sede.Sede.Codigo, Sede.Inventario);
        }

        public ListaDinamica<DetallePedido> Linea(string codigo, int cantidad)
        {
            ListaDinamica<DetallePedido> lineas = new ListaDinamica<DetallePedido>();
            lineas.Agregar(new DetallePedido(codigo, cantidad, 0));
            return lineas;
        }
    }
}
