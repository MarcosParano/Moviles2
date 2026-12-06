using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Moviles2.Services
{
    public class DialogService : IDialogService
    {
        public async Task MostrarAlertaAsync(string titulo, string mensaje, string boton = "OK")
        {
            if (Shell.Current != null)
            {
                await Shell.Current.DisplayAlertAsync(titulo, mensaje, boton);
            }
        }
    }
}