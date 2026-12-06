using System.Threading.Tasks;
using Moviles2.Services;

namespace Moviles2.Tests
{
    public class FakeMediaService : IMediaService
    {
        public CapturaFotoResult ResultadoConfigurado { get; set; } = new()
        {
            Estado = EstadoCapturaFoto.Exito,
            RutaArchivo = "/ruta/falsa/dni_test.jpg"
        };

        public int VecesQueVibro { get; private set; }

        public Task<CapturaFotoResult> CapturarYGuardarFotoAsync()
        {
            return Task.FromResult(ResultadoConfigurado);
        }

        public void Vibrar(int milisegundos = 200)
        {
            VecesQueVibro++;
        }
    }
}