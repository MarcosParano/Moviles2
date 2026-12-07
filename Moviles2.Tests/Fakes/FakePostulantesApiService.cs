using System.Threading.Tasks;
using Moviles2.Services;

namespace Moviles2.Tests
{
    public class FakePostulantesApiService : IPostulantesApiService
    {
        public ResultadoApiPostulantes ResultadoConfigurado { get; set; } = new()
        {
            Exito = true
        };

        public Task<ResultadoApiPostulantes> ObtenerPostulantesAsync()
        {
            return Task.FromResult(ResultadoConfigurado);
        }
    }
}