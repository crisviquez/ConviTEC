using System;
using System.IO;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using ConviTEC.Persistencia;
using Xunit;

namespace ConviTEC.Tests
{
    public class PersistenciaCasosTests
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
        public void GuardarYCargar_PedidoCancelado_ConservaElEstado()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                SedeLocal original = new SedeLocal(new Sede("LIB", "Liberia"));
                Pedido cancelado = new Pedido("LIB-0001", "LIB", "Canas");
                cancelado.Detalles.Agregar(new DetallePedido("CAF01", 1, 1000m));
                cancelado.Estado = EstadoPedido.Cancelado;
                original.Pedidos.Agregar(cancelado);

                AlmacenSede almacen = new AlmacenSede(carpeta);
                almacen.GuardarTodo(original);
                SedeLocal cargada = almacen.CargarSede(new Sede("LIB", "Liberia"));

                Assert.Equal(1, cargada.Pedidos.CantidadHistorial);
                Assert.Equal(0, cargada.Pedidos.CantidadPendientes);
                Assert.Equal(EstadoPedido.Cancelado, cargada.Pedidos.Buscar("LIB-0001").Estado);
            }
            finally
            {
                BorrarCarpeta(carpeta);
            }
        }

        [Fact]
        public void CargarPedidos_EstadoDesconocido_LanzaError()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenSede almacen = new AlmacenSede(carpeta);
                string json = "[{\"Id\":\"P1\",\"FechaCreacion\":\"2026-01-01T00:00:00\",\"Estado\":\"Raro\",\"CodigoSedeOrigen\":\"LIB\",\"CodigoDestino\":\"Canas\",\"TiempoTraslado\":0,\"SedesParticipantes\":[],\"Detalles\":[]}]";
                ArchivoJson.Escribir(almacen.RutaPedidos, json);
                bool lanzo = false;
                try
                {
                    almacen.CargarPedidos();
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
        public void CargarInventario_ProductoDuplicado_LanzaError()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenSede almacen = new AlmacenSede(carpeta);
                string fila = "{\"Codigo\":\"CAF01\",\"Nombre\":\"Cafe\",\"Descripcion\":\"d\",\"Categoria\":\"c\",\"Precio\":1,\"Cantidad\":2,\"Reservada\":0}";
                ArchivoJson.Escribir(almacen.RutaInventario, "[" + fila + "," + fila + "]");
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
        public void CargarVentas_VentaInvalida_LanzaErrorDeDatos()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenSede almacen = new AlmacenSede(carpeta);
                string json = "[{\"CodigoSede\":\"LIB\",\"CodigoProducto\":\"CAF01\",\"Cantidad\":0,\"PrecioUnitario\":1,\"FechaVenta\":\"2026-01-01T00:00:00\"}]";
                ArchivoJson.Escribir(almacen.RutaVentas, json);
                bool lanzo = false;
                try
                {
                    almacen.CargarVentas();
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
        public void AlmacenGlobal_SinArchivo_DevuelveVacio()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenGlobal almacen = new AlmacenGlobal(carpeta);
                Assert.Equal(0, almacen.Cargar().CantidadProductos);
            }
            finally
            {
                BorrarCarpeta(carpeta);
            }
        }

        [Fact]
        public void AlmacenGlobal_GuardarYCargar_ReconstruyeExistencias()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                InventarioGlobal original = new InventarioGlobal();
                Producto cafe = new Producto("CAF01", "Cafe", "Cafe molido", "Bebidas", 1500m);
                original.ActualizarExistencia(cafe, "LIB", 5);
                original.ActualizarExistencia(cafe, "SJO", 9);

                AlmacenGlobal almacen = new AlmacenGlobal(carpeta);
                almacen.Guardar(original);
                InventarioGlobal cargado = almacen.Cargar();

                ProductoGlobal producto = cargado.Consultar("CAF01");
                Assert.Equal("Cafe", producto.Producto.Nombre);
                Assert.Equal(1500m, producto.Producto.Precio);
                Assert.Equal(5, producto.ObtenerCantidad("LIB"));
                Assert.Equal(9, producto.ObtenerCantidad("SJO"));
            }
            finally
            {
                BorrarCarpeta(carpeta);
            }
        }

        [Fact]
        public void AlmacenGlobal_ArchivoDanado_LanzaError()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenGlobal almacen = new AlmacenGlobal(carpeta);
                ArchivoJson.Escribir(almacen.RutaGlobal, "esto no es json");
                bool lanzo = false;
                try
                {
                    almacen.Cargar();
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
        public void CargarPedidos_IdDuplicado_LanzaErrorDeDatos()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenSede almacen = new AlmacenSede(carpeta);
                string fila = "{\"Id\":\"P1\",\"FechaCreacion\":\"2026-01-01T00:00:00\",\"Estado\":\"Pendiente\",\"CodigoSedeOrigen\":\"LIB\",\"CodigoDestino\":\"Canas\",\"TiempoTraslado\":0,\"SedesParticipantes\":[],\"Detalles\":[]}";
                ArchivoJson.Escribir(almacen.RutaPedidos, "[" + fila + "," + fila + "]");
                bool lanzo = false;
                try
                {
                    almacen.CargarPedidos();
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
        public void CargarPedidos_IdVacio_LanzaErrorDeDatos()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenSede almacen = new AlmacenSede(carpeta);
                string json = "[{\"Id\":\"\",\"FechaCreacion\":\"2026-01-01T00:00:00\",\"Estado\":\"Pendiente\",\"CodigoSedeOrigen\":\"LIB\",\"CodigoDestino\":\"Canas\",\"TiempoTraslado\":0,\"SedesParticipantes\":[],\"Detalles\":[]}]";
                ArchivoJson.Escribir(almacen.RutaPedidos, json);
                bool lanzo = false;
                try
                {
                    almacen.CargarPedidos();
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
        public void CargarInventario_PrecioNegativo_LanzaErrorDeDatos()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenSede almacen = new AlmacenSede(carpeta);
                string json = "[{\"Codigo\":\"CAF01\",\"Nombre\":\"Cafe\",\"Descripcion\":\"d\",\"Categoria\":\"c\",\"Precio\":-1,\"Cantidad\":2,\"Reservada\":0}]";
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
