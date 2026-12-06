using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Media;
using Microsoft.Maui.Storage;

namespace Moviles2.Services
{
    public class MediaService : IMediaService
    {
        public async Task<CapturaFotoResult> CapturarYGuardarFotoAsync()
        {
            // 1. Verificar soporte de cámara
            if (!MediaPicker.Default.IsCaptureSupported)
            {
                return new CapturaFotoResult { Estado = EstadoCapturaFoto.NoSoportada };
            }

            // 2. Verificar y solicitar permiso de cámara en tiempo de ejecución
            var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.Camera>();
            }

            if (status != PermissionStatus.Granted)
            {
                return new CapturaFotoResult { Estado = EstadoCapturaFoto.PermisoDenegado };
            }

            // 3. Abrir la cámara y capturar la foto
            FileResult? photo = await MediaPicker.Default.CapturePhotoAsync();
            if (photo == null)
            {
                return new CapturaFotoResult { Estado = EstadoCapturaFoto.Cancelada };
            }

            // 4. Guardar la imagen en la carpeta interna permanente de la app
            string nombreArchivo = $"dni_{DateTime.Now:yyyyMMddHHmmss}.jpg";
            string rutaLocal = Path.Combine(FileSystem.AppDataDirectory, nombreArchivo);

            await using Stream sourceStream = await photo.OpenReadAsync();
            await using FileStream localFileStream = File.Create(rutaLocal);
            await sourceStream.CopyToAsync(localFileStream);

            return new CapturaFotoResult
            {
                Estado = EstadoCapturaFoto.Exito,
                RutaArchivo = rutaLocal
            };
        }

        public void Vibrar(int milisegundos = 200)
        {
            try
            {
                if (Vibration.Default.IsSupported)
                {
                    Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(milisegundos));
                }
            }
            catch (FeatureNotSupportedException)
            {
                // Evita excepciones en dispositivos o emuladores sin motor de vibración
            }
        }
    }
}