using System;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;
using ConviTEC.Web.Dtos;
using ConviTEC.Web.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ConviTEC.Web.Controllers
{
    // Inventario local de la sede: consultar, incorporar unidades, registrar productos y vender en mostrador.
    [ApiController]
    [Route("api/inventario")]
    public class InventarioController : ControladorBase
    {
        public InventarioController(ContextoSede contexto) : base(contexto)
        {
        }

        [HttpGet]
        public IActionResult Listar()
        {
            lock (Contexto.Sede)
            {
                ListaDinamica<ItemInventario> items = Contexto.Sede.Inventario.ListarOrdenado();
                ItemInventarioRespuesta[] resultado = new ItemInventarioRespuesta[items.Cantidad];
                for (int i = 0; i < items.Cantidad; i++)
                {
                    resultado[i] = Convertidor.Item(items.Obtener(i));
                }
                return Ok(resultado);
            }
        }

        // Búsqueda directa en el árbol AVL por código.
        [HttpGet("{codigo}")]
        public IActionResult Consultar(string codigo)
        {
            lock (Contexto.Sede)
            {
                if (codigo == null || codigo.Trim().Length == 0)
                {
                    return Error("Debe indicar un código.");
                }
                ItemInventario item = Contexto.Sede.Inventario.Consultar(codigo.Trim());
                if (item == null)
                {
                    return NotFound(new ErrorRespuesta("El producto " + codigo + " no existe en esta sede."));
                }
                return Ok(Convertidor.Item(item));
            }
        }

        [HttpPost("unidades")]
        public IActionResult AgregarUnidades([FromBody] UnidadesSolicitud solicitud)
        {
            if (solicitud == null || solicitud.CodigoProducto == null || solicitud.CodigoProducto.Trim().Length == 0)
            {
                return Error("Debe indicar el producto.");
            }
            string codigo = solicitud.CodigoProducto.Trim();
            try
            {
                lock (Contexto.Sede)
                {
                    Contexto.Sede.Inventario.AgregarUnidades(codigo, solicitud.Cantidad);
                }
            }
            catch (ArgumentException ex)
            {
                return Error(ex.Message);
            }
            Contexto.AvisarCambioInventario(UnCodigo(codigo));
            return Ok(new OperacionRespuesta("Se agregaron " + solicitud.Cantidad + " unidades de " + codigo + "."));
        }

        [HttpPost("productos")]
        public IActionResult RegistrarProducto([FromBody] ProductoNuevoSolicitud solicitud)
        {
            if (solicitud == null)
            {
                return Error("Faltan los datos del producto.");
            }
            if (solicitud.Codigo == null || solicitud.Codigo.Trim().Length == 0)
            {
                return Error("El código es obligatorio.");
            }
            if (solicitud.Nombre == null || solicitud.Nombre.Trim().Length == 0)
            {
                return Error("El nombre es obligatorio.");
            }
            if (solicitud.Precio <= 0)
            {
                return Error("El precio debe ser mayor que cero.");
            }
            if (solicitud.Cantidad < 0)
            {
                return Error("La cantidad no puede ser negativa.");
            }

            string codigo = solicitud.Codigo.Trim().ToUpperInvariant();
            string descripcion = Texto(solicitud.Descripcion);
            string categoria = Texto(solicitud.Categoria);
            if (categoria.Length == 0)
            {
                categoria = "General";
            }

            lock (Contexto.Sede)
            {
                if (Contexto.Sede.Inventario.Consultar(codigo) != null)
                {
                    return Error("El producto " + codigo + " ya existe en esta sede. Use \"Agregar unidades\".");
                }
                Producto producto = new Producto(codigo, solicitud.Nombre.Trim(), descripcion, categoria, solicitud.Precio);
                Contexto.Sede.Inventario.RegistrarProducto(producto, solicitud.Cantidad);
            }
            Contexto.AvisarCambioInventario(UnCodigo(codigo));
            return Ok(new OperacionRespuesta("Producto " + codigo + " registrado con " + solicitud.Cantidad + " unidades."));
        }

        // Venta directa en mostrador: descuenta unidades libres y registra la venta.
        [HttpPost("ventas")]
        public IActionResult VenderDirecto([FromBody] UnidadesSolicitud solicitud)
        {
            if (solicitud == null || solicitud.CodigoProducto == null || solicitud.CodigoProducto.Trim().Length == 0)
            {
                return Error("Debe indicar el producto.");
            }
            string codigo = solicitud.CodigoProducto.Trim();
            Venta venta = null;
            try
            {
                lock (Contexto.Sede)
                {
                    venta = Contexto.Sede.VenderDirecto(codigo, solicitud.Cantidad, DateTime.Now);
                }
            }
            catch (ArgumentException ex)
            {
                return Error(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Error(ex.Message);
            }
            Contexto.AvisarCambioInventario(UnCodigo(codigo));
            return Ok(new OperacionRespuesta("Venta registrada: " + venta.Cantidad + " x " + codigo + " = ₡" + venta.MontoTotal.ToString("N0") + "."));
        }

        private ListaDinamica<string> UnCodigo(string codigo)
        {
            ListaDinamica<string> codigos = new ListaDinamica<string>();
            codigos.Agregar(codigo);
            return codigos;
        }

        private string Texto(string valor)
        {
            if (valor == null)
            {
                return "";
            }
            return valor.Trim();
        }
    }
}
