using System.Threading.Tasks;

namespace Moviles2.Services
{
    public enum EstadoCapturaFoto
    {
        Exito,
        NoSoportada,
        PermisoDenegado,
        Cancelada
    }

    public class CapturaFotoResult
    {
        public EstadoCapturaFoto Estado { get; init; }
        public string? RutaArchivo { get; init; }
    }

    public interface IMediaService
    {
        Task<CapturaFotoResult> CapturarYGuardarFotoAsync();
        void Vibrar(int milisegundos = 200);
    }
}