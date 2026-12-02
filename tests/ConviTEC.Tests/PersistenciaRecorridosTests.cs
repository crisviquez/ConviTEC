using System;
using System.IO;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;
using ConviTEC.Persistencia;
using Xunit;

namespace ConviTEC.Tests
{
    public class PersistenciaRecorridosTests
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
        public void Recorridos_GuardarYCargar_ConservaParadasYEstado()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                RecorridoEntrega terminado = new RecorridoEntrega("SJO-R001", "SJO", "11:00", "San José (Sede)", new DateTime(2026, 11, 25, 11, 0, 0));
                ParadaRealizada parada = new ParadaRealizada("Heredia", 20, 20, new DateTime(2026, 11, 25, 11, 20, 0));
                parada.Camino.Agregar("San José (Sede)");
                parada.Camino.Agregar("Heredia");
                parada.IdsPedidos.Agregar("SJO-0001");
                terminado.Paradas.Agregar(parada);
                terminado.TiempoTotal = 20;
                terminado.UbicacionActual = "Heredia";
                terminado.Estado = EstadoRecorrido.Finalizado;
                RecorridoEntrega enCurso = new RecorridoEntrega("SJO-R002", "SJO", "15:00", "San José (Sede)", DateTime.Now);

                ListaDinamica<RecorridoEntrega> lista = new ListaDinamica<RecorridoEntrega>();
                lista.Agregar(terminado);
                lista.Agregar(enCurso);

                AlmacenRecorridos almacen = new AlmacenRecorridos(carpeta);
                almacen.Guardar(lista);
                ListaDinamica<RecorridoEntrega> cargados = new AlmacenRecorridos(carpeta).Cargar();

                Assert.Equal(2, cargados.Cantidad);
                RecorridoEntrega primero = cargados.Obtener(0);
                Assert.Equal("SJO-R001", primero.Id);
                Assert.Equal(EstadoRecorrido.Finalizado, primero.Estado);
                Assert.Equal(20, primero.TiempoTotal);
                Assert.Equal("Heredia", primero.UbicacionActual);
                Assert.Equal(2, primero.Paradas.Obtener(0).Camino.Cantidad);
                Assert.Equal("SJO-0001", primero.Paradas.Obtener(0).IdsPedidos.Obtener(0));
                Assert.Equal(EstadoRecorrido.EnCurso, cargados.Obtener(1).Estado);
            }
            finally
            {
                BorrarCarpeta(carpeta);
            }
        }

        [Fact]
        public void Recorridos_SinArchivo_ListaVacia()
        {
            string carpeta = CrearCarpetaTemporal();
            Assert.Equal(0, new AlmacenRecorridos(carpeta).Cargar().Cantidad);
        }

        [Fact]
        public void Recorridos_ArchivoDanado_LanzaInvalidData()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                AlmacenRecorridos almacen = new AlmacenRecorridos(carpeta);
                ArchivoJson.Escribir(almacen.RutaRecorridos, "{ esto no es una lista");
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
        public void MotivoDePedidoEIdPedidoDeVenta_SobrevivenAlReinicio()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                SedeLocal sede = new SedeLocal(new Sede("LIB", "Liberia"));
                Pedido cancelado = new Pedido("LIB-0001", "LIB", "Cartago");
                cancelado.Detalles.Agregar(new DetallePedido("CAF01", 1, 3500m));
                cancelado.Motivo = "No existe una ruta";
                sede.RegistrarPedidoCancelado(cancelado, new ListaDinamica<DetallePedido>());

                Pedido entregado = new Pedido("LIB-0002", "LIB", "Cañas");
                entregado.Detalles.Agregar(new DetallePedido("CAF01", 2, 3500m));
                sede.Pedidos.Agregar(entregado);
                sede.EntregarPedido("LIB-0002", 65);

                AlmacenSede almacen = new AlmacenSede(carpeta);
                almacen.GuardarTodo(sede);
                SedeLocal cargada = almacen.CargarSede(new Sede("LIB", "Liberia"));

                Assert.Equal("No existe una ruta", cargada.Pedidos.Buscar("LIB-0001").Motivo);
                Assert.Equal(EstadoPedido.Cancelado, cargada.Pedidos.Buscar("LIB-0001").Estado);
                Assert.Equal("LIB-0002", cargada.Ventas.ObtenerTodas().Obtener(0).IdPedido);
                Assert.Equal(65, cargada.Pedidos.Buscar("LIB-0002").TiempoTraslado);
            }
            finally
            {
                BorrarCarpeta(carpeta);
            }
        }

        [Fact]
        public void ConfiguracionRed_ArchivoDelRepositorio_TieneCuatroSedes()
        {
            string ruta = UtilPruebas.BuscarArchivoRepositorio(Path.Combine("datos_ejemplo", "sedes.json"));
            ListaDinamica<SedeConfigurada> sedes = ConfiguracionRed.CargarSedes(ruta);

            Assert.Equal(4, sedes.Cantidad);
            SedeConfigurada liberia = ConfiguracionRed.Buscar(sedes, "lib");
            Assert.NotNull(liberia);
            Assert.Equal("Liberia (Sede)", liberia.Vertice);
            Assert.Null(ConfiguracionRed.Buscar(sedes, "XXX"));
        }

        [Fact]
        public void ConfiguracionRed_CodigoRepetido_LanzaInvalidData()
        {
            string carpeta = CrearCarpetaTemporal();
            try
            {
                string ruta = Path.Combine(carpeta, "sedes.json");
                ArchivoJson.Escribir(ruta, "[{\"Codigo\":\"LIB\"},{\"Codigo\":\"lib\"}]");
                bool lanzo = false;
                try
                {
                    ConfiguracionRed.CargarSedes(ruta);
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
        public void ConfiguracionRed_SinArchivo_LanzaFileNotFound()
        {
            bool lanzo = false;
            try
            {
                ConfiguracionRed.CargarSedes(Path.Combine(CrearCarpetaTemporal(), "sedes.json"));
            }
            catch (FileNotFoundException)
            {
                lanzo = true;
            }
            Assert.True(lanzo);
        }
    }
}
