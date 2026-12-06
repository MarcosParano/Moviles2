using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Moviles2.Models;
using Moviles2.Services;

namespace Moviles2.ViewModels
{
    public class TramiteViewModel : BindableObject
    {
        private readonly TramiteService _tramiteService;
        private readonly IDialogService _dialogService;
        private readonly IMediaService _mediaService;

        private TramiteVigilador _tramite = new();
        private string _mensajeEstado = "Completá los datos y requisitos del postulante.";
        private string? _rutaFotoDni;

        public TramiteVigilador Tramite
        {
            get => _tramite;
            set
            {
                _tramite = value;
                OnPropertyChanged();
                RutaFotoDni = _tramite?.RutaFotoDni;
            }
        }

        public string MensajeEstado
        {
            get => _mensajeEstado;
            set { _mensajeEstado = value; OnPropertyChanged(); }
        }

        public string? RutaFotoDni
        {
            get => _rutaFotoDni;
            set { _rutaFotoDni = value; OnPropertyChanged(); }
        }

        public ICommand TomarFotoCommand { get; }
        public ICommand GuardarTramiteCommand { get; }
        public ICommand PresentarTramiteCommand { get; }
        public ICommand VerResumenCommand { get; }
        public ICommand MostrarPostulantesCommand { get; }

        public TramiteViewModel(
            TramiteService tramiteService,
            IDialogService dialogService,
            IMediaService mediaService)
        {
            _tramiteService = tramiteService;
            _dialogService = dialogService;
            _mediaService = mediaService;

            TomarFotoCommand = new Command(async () => await TomarFotoDniAsync());
            GuardarTramiteCommand = new Command(async () => await GuardarTramiteAsync());
            PresentarTramiteCommand = new Command(async () => await PresentarTramiteAsync());
            VerResumenCommand = new Command(async () => await IrAResumenAsync());
            MostrarPostulantesCommand = new Command(async () => await IrAPostulantesAsync());

            _ = CargarTramiteLocalAsync();
        }

        private async Task CargarTramiteLocalAsync()
        {
            try
            {
                var guardado = await _tramiteService.ObtenerTramiteGuardadoAsync();
                if (guardado != null)
                {
                    Tramite = guardado;
                    RutaFotoDni = guardado.RutaFotoDni;
                    MensajeEstado = $"Cargado desde SQLite: {Tramite.EstadoGeneral}";
                }
            }
            catch (Exception ex)
            {
                MensajeEstado = $"Error al leer SQLite: {ex.Message}";
            }
        }

        private async Task TomarFotoDniAsync()
        {
            try
            {
                CapturaFotoResult resultado = await _mediaService.CapturarYGuardarFotoAsync();

                switch (resultado.Estado)
                {
                    case EstadoCapturaFoto.NoSoportada:
                        await _dialogService.MostrarAlertaAsync(
                            "Cámara no disponible",
                            "Este dispositivo no soporta la captura de fotos.",
                            "OK");
                        return;

                    case EstadoCapturaFoto.PermisoDenegado:
                        await _dialogService.MostrarAlertaAsync(
                            "Permiso denegado",
                            "Necesitás habilitar el permiso de cámara para sacar la foto del DNI o perfil.",
                            "OK");
                        return;

                    case EstadoCapturaFoto.Cancelada:
                        return;

                    case EstadoCapturaFoto.Exito:
                        Tramite.RutaFotoDni = resultado.RutaArchivo;
                        RutaFotoDni = resultado.RutaArchivo;
                        MensajeEstado = "Foto del DNI/perfil capturada correctamente.";

                        _mediaService.Vibrar(200);

                        await _dialogService.MostrarAlertaAsync(
                            "Foto guardada",
                            "La foto del DNI/perfil se cargó correctamente.",
                            "OK");
                        break;
                }
            }
            catch (Exception ex)
            {
                MensajeEstado = $"Error de cámara: {ex.Message}";
                await _dialogService.MostrarAlertaAsync(
                    "Error",
                    $"No se pudo capturar la foto: {ex.Message}",
                    "OK");
            }
        }

        private async Task GuardarTramiteAsync()
        {
            try
            {
                await _tramiteService.GuardarProgresoAsync(Tramite);
                OnPropertyChanged(nameof(Tramite));
                MensajeEstado = $"Guardado localmente ({Tramite.EstadoGeneral}).";

                _mediaService.Vibrar(150);

                await _dialogService.MostrarAlertaAsync(
                    "Guardado",
                    "El progreso se guardó en la base local.",
                    "OK");
            }
            catch (ArgumentException ex)
            {
                MensajeEstado = ex.Message;
                await _dialogService.MostrarAlertaAsync("Datos inválidos", ex.Message, "OK");
            }
            catch (Exception ex)
            {
                MensajeEstado = $"Error al guardar: {ex.Message}";
            }
        }

        private async Task PresentarTramiteAsync()
        {
            try
            {
                bool presentado = await _tramiteService.PresentarTramiteAsync(Tramite);

                if (!presentado)
                {
                    MensajeEstado = "Faltan requisitos obligatorios o el nombre es inválido.";
                    await _dialogService.MostrarAlertaAsync(
                        "Incompleto",
                        "Ingresá un nombre válido (mín. 3 letras) y marcá los 5 requisitos.",
                        "OK");
                    return;
                }

                OnPropertyChanged(nameof(Tramite));
                MensajeEstado = $"¡Trámite presentado! ({Tramite.EstadoGeneral})";

                _mediaService.Vibrar(300);

                await _dialogService.MostrarAlertaAsync(
                    "Trámite Presentado",
                    $"Habilitación aprobada para {Tramite.NombreSolicitante}.",
                    "OK");
            }
            catch (Exception ex)
            {
                MensajeEstado = $"Error al presentar: {ex.Message}";
            }
        }

        private async Task IrAResumenAsync()
        {
            try
            {
                var parametros = new Dictionary<string, object>
                {
                    { "TramiteActual", Tramite }
                };
                await Shell.Current.GoToAsync("ResumenTramitePage", parametros);
            }
            catch (Exception ex)
            {
                MensajeEstado = $"Error al navegar al resumen: {ex.Message}";
            }
        }

        private async Task IrAPostulantesAsync()
        {
            try
            {
                await Shell.Current.GoToAsync("///ListaPostulantesPage");
            }
            catch (Exception ex)
            {
                MensajeEstado = $"Error al navegar a postulantes: {ex.Message}";
            }
        }
    }
}