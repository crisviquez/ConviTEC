using System;
using System.IO;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using ConviTEC.Persistencia;
using Xunit;

namespace ConviTEC.Tests
{
    public class PersistenciaTests
    {
        private string CrearCarpetaTemporal()
        {
            return Path.Combine(Path.GetTempPath(), "convitec_" + Guid.NewGuid().ToString());
        }

        private void BorrarCarpeta(string carpeta)
        {
            if (Directory.Exists(carpeta) == true)
            {
                Directory.Delete(carpeta, true);
            }
        }

        [Fact]
        public void CargarSede_SinArchivos_DevuelveSedeVacia()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenSede almacen = new AlmacenSede(carpeta);
                SedeLocal sede = almacen.CargarSede(new Sede("LIB", "Liberia"));

                Assert.Equal(0, sede.Inventario.CantidadProductos);
                Assert.Equal(0, sede.Pedidos.CantidadHistorial);
                Assert.Equal(0, sede.Ventas.Cantidad);
            }
            finally
            {
                BorrarCarpeta(carpeta);
            }
        }

        [Fact]
        public void GuardarYCargar_ReconstruyeInventarioPedidosYVentas()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                Sede datosSede = new Sede("LIB", "Liberia");
                SedeLocal original = new SedeLocal(datosSede);

                Producto cafe = new Producto("CAF01", "Cafe", "Cafe molido", "Bebidas", 1500m);
                original.Inventario.RegistrarProducto(cafe, 20);
                original.Inventario.Reservar("CAF01", 5);

                Pedido pendiente = new Pedido("LIB-0001", "LIB", "Canas");
                pendiente.Detalles.Agregar(new DetallePedido("CAF01", 2, 1500m));
                pendiente.AgregarSedeParticipante("SJO");
                original.Pedidos.Agregar(pendiente);

                Pedido entregado = new Pedido("LIB-0002", "LIB", "Canas");
                entregado.Detalles.Agregar(new DetallePedido("CAF01", 1, 1500m));
                original.Pedidos.Agregar(entregado);
                original.EntregarPedido("LIB-0002", 65);

                AlmacenSede almacen = new AlmacenSede(carpeta);
                almacen.GuardarTodo(original);

                SedeLocal cargada = almacen.CargarSede(datosSede);

                ItemInventario item = cargada.Inventario.Consultar("CAF01");
                Assert.Equal(20, item.Cantidad);
                Assert.Equal(5, item.Reservada);
                Assert.Equal("Cafe", item.Producto.Nombre);

                Assert.Equal(2, cargada.Pedidos.CantidadHistorial);
                Assert.Equal(1, cargada.Pedidos.CantidadPendientes);
                Pedido pedidoCargado = cargada.Pedidos.Buscar("LIB-0001");
                Assert.Equal("Canas", pedidoCargado.CodigoDestino);
                Assert.Equal(1, pedidoCargado.SedesParticipantes.Cantidad);
                Assert.Equal(3000m, pedidoCargado.MontoTotal);
                Assert.Equal(65, cargada.Pedidos.Buscar("LIB-0002").TiempoTraslado);

                Assert.Equal(1, cargada.Ventas.Cantidad);
                Assert.Equal(1500m, cargada.Ventas.TotalIngresos());
            }
            finally
            {
                BorrarCarpeta(carpeta);
            }
        }

        [Fact]
        public void CargarInventario_ArchivoDanado_LanzaError()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenSede almacen = new AlmacenSede(carpeta);
                ArchivoJson.Escribir(almacen.RutaInventario, "esto no es json");
                bool lanzo = false;
                try
                {
                    almacen.CargarInventario();
                }
                catch (InvalidDataException)
                {
                    lanzo = true;
                }
                Assert.True(lanzo);
            }
            finally
            {
                BorrarCarpeta(carpeta);
            }
        }

        [Fact]
        public void CargarInventario_ReservadaMayorQueCantidad_LanzaError()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenSede almacen = new AlmacenSede(carpeta);
                string json = "[{\"Codigo\":\"CAF01\",\"Nombre\":\"Cafe\",\"Descripcion\":\"d\",\"Categoria\":\"c\",\"Precio\":1,\"Cantidad\":2,\"Reservada\":5}]";
                ArchivoJson.Escribir(almacen.RutaInventario, json);
                bool lanzo = false;
                try
                {
                    almacen.CargarInventario();
                }
                catch (InvalidDataException)
                {
                    lanzo = true;
                }
                Assert.True(lanzo);
            }
            finally
            {
                BorrarCarpeta(carpeta);
            }
        }
    }
}
