using Moviles2.Repositories;
using Moviles2.Services;
using Moviles2.ViewModels;
using Xunit;

namespace Moviles2.Tests
{
    public class TramiteViewModelCameraTests
    {
        private TramiteService CrearTramiteServiceEnMemoria()
        {
            var repoFake = new TramiteRepositoryFake();
            return new TramiteService(repoFake);
        }

        [Fact]
        public void TomarFotoCommand_CuandoCapturaEsExitosa_ActualizaRutaVibraYMuestraAlerta()
        {
            // Arrange
            var tramiteService = CrearTramiteServiceEnMemoria();
            var fakeDialog = new FakeDialogService();
            var fakeMedia = new FakeMediaService
            {
                ResultadoConfigurado = new CapturaFotoResult
                {
                    Estado = EstadoCapturaFoto.Exito,
                    RutaArchivo = "/storage/app/dni_123.jpg"
                }
            };
            var vm = new TramiteViewModel(tramiteService, fakeDialog, fakeMedia);

            // Act
            vm.TomarFotoCommand.Execute(null);

            // Assert
            Assert.Equal("/storage/app/dni_123.jpg", vm.RutaFotoDni);
            Assert.Equal("/storage/app/dni_123.jpg", vm.Tramite.RutaFotoDni);
            Assert.Equal(1, fakeMedia.VecesQueVibro);
            Assert.Single(fakeDialog.AlertasMostradas);
            Assert.Equal("Foto guardada", fakeDialog.AlertasMostradas[0].Titulo);
        }

        [Fact]
        public void TomarFotoCommand_CuandoPermisoEsDenegado_NoGuardaRutaYMuestraAlerta()
        {
            // Arrange
            var tramiteService = CrearTramiteServiceEnMemoria();
            var fakeDialog = new FakeDialogService();
            var fakeMedia = new FakeMediaService
            {
                ResultadoConfigurado = new CapturaFotoResult
                {
                    Estado = EstadoCapturaFoto.PermisoDenegado
                }
            };
            var vm = new TramiteViewModel(tramiteService, fakeDialog, fakeMedia);

            // Act
            vm.TomarFotoCommand.Execute(null);

            // Assert
            Assert.Null(vm.RutaFotoDni);
            Assert.Equal(0, fakeMedia.VecesQueVibro);
            Assert.Single(fakeDialog.AlertasMostradas);
            Assert.Equal("Permiso denegado", fakeDialog.AlertasMostradas[0].Titulo);
        }

        [Fact]
        public void TomarFotoCommand_CuandoUsuarioCancela_NoGuardaRutaNiMuestraAlerta()
        {
            // Arrange
            var tramiteService = CrearTramiteServiceEnMemoria();
            var fakeDialog = new FakeDialogService();
            var fakeMedia = new FakeMediaService
            {
                ResultadoConfigurado = new CapturaFotoResult
                {
                    Estado = EstadoCapturaFoto.Cancelada
                }
            };
            var vm = new TramiteViewModel(tramiteService, fakeDialog, fakeMedia);

            // Act
            vm.TomarFotoCommand.Execute(null);

            // Assert
            Assert.Null(vm.RutaFotoDni);
            Assert.Equal(0, fakeMedia.VecesQueVibro);
            Assert.Empty(fakeDialog.AlertasMostradas);
        }
    }
}