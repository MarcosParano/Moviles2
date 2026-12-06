using System.Collections.Generic;
using System.Threading.Tasks;
using Moviles2.Services;

namespace Moviles2.Tests
{
    public class FakeDialogService : IDialogService
    {
        public List<(string Titulo, string Mensaje)> AlertasMostradas { get; } = new();

        public Task MostrarAlertaAsync(string titulo, string mensaje, string boton = "OK")
        {
            AlertasMostradas.Add((titulo, mensaje));
            return Task.CompletedTask;
        }
    }
}