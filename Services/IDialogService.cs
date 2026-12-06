using System.Threading.Tasks;

namespace Moviles2.Services
{
    public interface IDialogService
    {
        Task MostrarAlertaAsync(string titulo, string mensaje, string boton = "OK");
    }
}