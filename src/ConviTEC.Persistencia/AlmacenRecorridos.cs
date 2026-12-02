using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ConviTEC.Estructuras;
using ConviTEC.Modelo;

namespace ConviTEC.Persistencia
{
    public class ParadaRealizadaDto
    {
        public string Destino { get; set; }
        public int Minutos { get; set; }
        public int MinutosAcumulados { get; set; }
        public DateTime Fecha { get; set; }
        public List<string> Camino { get; set; }
        public List<string> IdsPedidos { get; set; }

        public ParadaRealizadaDto()
        {
            Camino = new List<string>();
            IdsPedidos = new List<string>();
        }
    }

    public class RecorridoEntregaDto
    {
        public string Id { get; set; }
        public string CodigoSede { get; set; }
        public string Salida { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Estado { get; set; }
        public string UbicacionInicial { get; set; }
        public string UbicacionActual { get; set; }
        public int TiempoTotal { get; set; }
        public List<ParadaRealizadaDto> Paradas { get; set; }

        public RecorridoEntregaDto()
        {
            Paradas = new List<ParadaRealizadaDto>();
        }
    }

    // Guarda los recorridos de entrega de una sede en recorridos.json (incluido el que esté en curso).
    public class AlmacenRecorridos
    {
        private string carpeta;

        public AlmacenRecorridos(string carpeta)
        {
            if (carpeta == null || carpeta.Length == 0)
            {
                throw new ArgumentException("La carpeta no puede estar vacía.", "carpeta");
            }
            this.carpeta = carpeta;
        }

        public string RutaRecorridos
        {
            get { return Path.Combine(carpeta, "recorridos.json"); }
        }

        public void Guardar(ListaDinamica<RecorridoEntrega> recorridos)
        {
            List<RecorridoEntregaDto> dtos = new List<RecorridoEntregaDto>();
            for (int i = 0; i < recorridos.Cantidad; i++)
            {
                RecorridoEntrega recorrido = recorridos.Obtener(i);
                RecorridoEntregaDto dto = new RecorridoEntregaDto();
                dto.Id = recorrido.Id;
                dto.CodigoSede = recorrido.CodigoSede;
                dto.Salida = recorrido.Salida;
                dto.FechaInicio = recorrido.FechaInicio;
                dto.FechaFin = recorrido.FechaFin;
                dto.UbicacionInicial = recorrido.UbicacionInicial;
                dto.UbicacionActual = recorrido.UbicacionActual;
                dto.TiempoTotal = recorrido.TiempoTotal;
                if (recorrido.Estado == EstadoRecorrido.EnCurso)
                {
                    dto.Estado = "EnCurso";
                }
                else
                {
                    dto.Estado = "Finalizado";
                }

                for (int j = 0; j < recorrido.Paradas.Cantidad; j++)
                {
                    ParadaRealizada parada = recorrido.Paradas.Obtener(j);
                    ParadaRealizadaDto paradaDto = new ParadaRealizadaDto();
                    paradaDto.Destino = parada.Destino;
                    paradaDto.Minutos = parada.Minutos;
                    paradaDto.MinutosAcumulados = parada.MinutosAcumulados;
                    paradaDto.Fecha = parada.Fecha;
                    for (int k = 0; k < parada.Camino.Cantidad; k++)
                    {
                        paradaDto.Camino.Add(parada.Camino.Obtener(k));
                    }
                    for (int k = 0; k < parada.IdsPedidos.Cantidad; k++)
                    {
                        paradaDto.IdsPedidos.Add(parada.IdsPedidos.Obtener(k));
                    }
                    dto.Paradas.Add(paradaDto);
                }
                dtos.Add(dto);
            }

            JsonSerializerOptions opciones = new JsonSerializerOptions();
            opciones.WriteIndented = true;
            ArchivoJson.Escribir(RutaRecorridos, JsonSerializer.Serialize(dtos, opciones));
        }

        // Si no hay archivo, devuelve una lista vacía.
        public ListaDinamica<RecorridoEntrega> Cargar()
        {
            ListaDinamica<RecorridoEntrega> recorridos = new ListaDinamica<RecorridoEntrega>();
            string json = ArchivoJson.Leer(RutaRecorridos);
            if (json == null || json.Trim().Length == 0)
            {
                return recorridos;
            }

            List<RecorridoEntregaDto> dtos = null;
            try
            {
                dtos = JsonSerializer.Deserialize<List<RecorridoEntregaDto>>(json);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("El archivo está dañado: " + RutaRecorridos, ex);
            }
            if (dtos == null)
            {
                throw new InvalidDataException("El archivo no tiene datos válidos: " + RutaRecorridos);
            }

            for (int i = 0; i < dtos.Count; i++)
            {
                RecorridoEntregaDto dto = dtos[i];
                if (dto == null || dto.Id == null || dto.Id.Length == 0)
                {
                    throw new InvalidDataException("Hay un recorrido sin id en: " + RutaRecorridos);
                }

                RecorridoEntrega recorrido = new RecorridoEntrega(dto.Id, dto.CodigoSede, dto.Salida, dto.UbicacionInicial, dto.FechaInicio);
                recorrido.FechaFin = dto.FechaFin;
                recorrido.UbicacionActual = dto.UbicacionActual;
                recorrido.TiempoTotal = dto.TiempoTotal;
                if (dto.Estado == "EnCurso")
                {
                    recorrido.Estado = EstadoRecorrido.EnCurso;
                }
                else
                {
                    recorrido.Estado = EstadoRecorrido.Finalizado;
                }

                if (dto.Paradas != null)
                {
                    for (int j = 0; j < dto.Paradas.Count; j++)
                    {
                        ParadaRealizadaDto paradaDto = dto.Paradas[j];
                        if (paradaDto == null)
                        {
                            continue;
                        }
                        ParadaRealizada parada = new ParadaRealizada(paradaDto.Destino, paradaDto.Minutos, paradaDto.MinutosAcumulados, paradaDto.Fecha);
                        if (paradaDto.Camino != null)
                        {
                            for (int k = 0; k < paradaDto.Camino.Count; k++)
                            {
                                parada.Camino.Agregar(paradaDto.Camino[k]);
                            }
                        }
                        if (paradaDto.IdsPedidos != null)
                        {
                            for (int k = 0; k < paradaDto.IdsPedidos.Count; k++)
                            {
                                parada.IdsPedidos.Agregar(paradaDto.IdsPedidos[k]);
                            }
                        }
                        recorrido.Paradas.Agregar(parada);
                    }
                }
                recorridos.Agregar(recorrido);
            }
            return recorridos;
        }
    }
}
