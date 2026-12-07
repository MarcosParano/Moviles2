using System.Collections.Generic;
using System.Threading.Tasks;
using Moviles2.Models;

namespace Moviles2.Services
{
    public class ResultadoApiPostulantes
    {
        public bool Exito { get; init; }
        public List<PostulanteApi> Postulantes { get; init; } = new();
        public string MensajeError { get; init; } = string.Empty;
    }

    public interface IPostulantesApiService
    {
        Task<ResultadoApiPostulantes> ObtenerPostulantesAsync();
    }
}