using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Moviles2.Models;

namespace Moviles2.Services
{
    public class PostulantesApiService : IPostulantesApiService
    {
        private readonly HttpClient _httpClient;
        private const string UrlPostulantes = "https://jsonplaceholder.typicode.com/users";

        public PostulantesApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResultadoApiPostulantes> ObtenerPostulantesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(UrlPostulantes);

                if (!response.IsSuccessStatusCode)
                {
                    string mensajeHttp = response.StatusCode switch
                    {
                        HttpStatusCode.NotFound => "Error 404: Recurso no encontrado.",
                        HttpStatusCode.InternalServerError => "Error 500: Fallo del servidor.",
                        HttpStatusCode.ServiceUnavailable => "Error 503: Servidor en mantenimiento.",
                        _ => $"Error HTTP {(int)response.StatusCode}."
                    };

                    return new ResultadoApiPostulantes
                    {
                        Exito = false,
                        MensajeError = mensajeHttp
                    };
                }

                string json = await response.Content.ReadAsStringAsync();
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var listaApi = JsonSerializer.Deserialize<List<PostulanteApi>>(json, opciones)
                               ?? new List<PostulanteApi>();

                return new ResultadoApiPostulantes
                {
                    Exito = true,
                    Postulantes = listaApi
                };
            }
            catch (TaskCanceledException)
            {
                return new ResultadoApiPostulantes
                {
                    Exito = false,
                    MensajeError = "Timeout: El servidor tardó demasiado en responder."
                };
            }
            catch (HttpRequestException ex)
            {
                return new ResultadoApiPostulantes
                {
                    Exito = false,
                    MensajeError = $"Error de red o sin conexión: {ex.Message}"
                };
            }
            catch (JsonException)
            {
                return new ResultadoApiPostulantes
                {
                    Exito = false,
                    MensajeError = "Error de formato en los datos recibidos."
                };
            }
            catch (Exception ex)
            {
                return new ResultadoApiPostulantes
                {
                    Exito = false,
                    MensajeError = $"Error inesperado: {ex.Message}"
                };
            }
        }
    }
}