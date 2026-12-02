using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ConviTEC.Estructuras;
using ConviTEC.Logica;
using ConviTEC.Modelo;

namespace ConviTEC.Persistencia
{
    // Una fila por producto y sede, para que el JSON sea plano y fácil de leer.
    public class ExistenciaGlobalDto
    {
        public string CodigoProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public string CodigoSede { get; set; }
        public int Disponible { get; set; }
    }

    // Guarda y carga la copia del inventario global en la carpeta de la sede.
    public class AlmacenGlobal
    {
        private string carpeta;

        public AlmacenGlobal(string carpeta)
        {
            if (carpeta == null || carpeta.Length == 0)
            {
                throw new ArgumentException("La carpeta no puede estar vacía.", "carpeta");
            }
            this.carpeta = carpeta;
        }

        public string RutaGlobal
        {
            get { return Path.Combine(carpeta, "inventario_global.json"); }
        }

        public void Guardar(InventarioGlobal global)
        {
            ListaDinamica<ProductoGlobal> catalogo = global.ListarCatalogo();
            List<ExistenciaGlobalDto> dtos = new List<ExistenciaGlobalDto>();

            for (int i = 0; i < catalogo.Cantidad; i++)
            {
                ProductoGlobal producto = catalogo.Obtener(i);
                for (int j = 0; j < producto.Existencias.Cantidad; j++)
                {
                    ExistenciaSede existencia = producto.Existencias.Obtener(j);
                    ExistenciaGlobalDto dto = new ExistenciaGlobalDto();
                    dto.CodigoProducto = producto.Producto.Codigo;
                    dto.Nombre = producto.Producto.Nombre;
                    dto.Descripcion = producto.Producto.Descripcion;
                    dto.Categoria = producto.Producto.Categoria;
                    dto.Precio = producto.Producto.Precio;
                    dto.CodigoSede = existencia.CodigoSede;
                    dto.Disponible = existencia.Cantidad;
                    dtos.Add(dto);
                }
            }

            JsonSerializerOptions opciones = new JsonSerializerOptions();
            opciones.WriteIndented = true;
            ArchivoJson.Escribir(RutaGlobal, JsonSerializer.Serialize(dtos, opciones));
        }

        // Si no hay archivo, devuelve un inventario global vacío.
        public InventarioGlobal Cargar()
        {
            InventarioGlobal global = new InventarioGlobal();
            string json = ArchivoJson.Leer(RutaGlobal);
            if (json == null || json.Trim().Length == 0)
            {
                return global;
            }

            List<ExistenciaGlobalDto> dtos = null;
            try
            {
                dtos = JsonSerializer.Deserialize<List<ExistenciaGlobalDto>>(json);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("El archivo está dañado: " + RutaGlobal, ex);
            }
            if (dtos == null)
            {
                throw new InvalidDataException("El archivo no tiene datos válidos: " + RutaGlobal);
            }

            for (int i = 0; i < dtos.Count; i++)
            {
                ExistenciaGlobalDto dto = dtos[i];
                if (dto.CodigoProducto == null || dto.CodigoProducto.Length == 0 ||
                    dto.CodigoSede == null || dto.CodigoSede.Length == 0 || dto.Disponible < 0)
                {
                    throw new InvalidDataException("Fila inválida en el inventario global: " + RutaGlobal);
                }
                Producto producto = new Producto(dto.CodigoProducto, dto.Nombre, dto.Descripcion, dto.Categoria, dto.Precio);
                global.ActualizarExistencia(producto, dto.CodigoSede, dto.Disponible);
            }
            return global;
        }
    }
}
