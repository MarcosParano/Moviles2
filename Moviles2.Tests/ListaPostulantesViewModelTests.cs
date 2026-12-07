using System.Collections.Generic;
using Moviles2.Models;
using Moviles2.Repositories;
using Moviles2.Services;
using Moviles2.ViewModels;
using Xunit;

namespace Moviles2.Tests
{
    public class ListaPostulantesViewModelTests
    {
        [Fact]
        public void CargarDatosCommand_CuandoApiRespondeExito_AgregaPostulantesALaLista()
        {
            // Arrange
            var repoFake = new TramiteRepositoryFake();
            var apiFake = new FakePostulantesApiService
            {
                ResultadoConfigurado = new ResultadoApiPostulantes
                {
                    Exito = true,
                    Postulantes = new List<PostulanteApi>
                    {
                        new() { Name = "Juan Pérez" },
                        new() { Name = "María Gómez" }
                    }
                }
            };
            var vm = new ListaPostulantesViewModel(apiFake, repoFake);

            // Act
            vm.CargarDatosCommand.Execute(null);

            // Assert
            Assert.Equal(2, vm.Postulantes.Count);
            Assert.False(vm.EstaCargando);
            Assert.Contains("Éxito", vm.MensajeEstado);
        }

        [Fact]
        public void CargarDatosCommand_CuandoApiDevuelveError404_MuestraMensajeDeError()
        {
            // Arrange
            var repoFake = new TramiteRepositoryFake();
            var apiFake = new FakePostulantesApiService
            {
                ResultadoConfigurado = new ResultadoApiPostulantes
                {
                    Exito = false,
                    MensajeError = "Error 404: Recurso no encontrado."
                }
            };
            var vm = new ListaPostulantesViewModel(apiFake, repoFake);

            // Act
            vm.CargarDatosCommand.Execute(null);

            // Assert
            Assert.Empty(vm.Postulantes);
            Assert.False(vm.EstaCargando);
            Assert.Equal("Error 404: Recurso no encontrado.", vm.MensajeEstado);
        }

        [Fact]
        public void CargarDatosCommand_CuandoHayTimeout_MuestraMensajeDeTimeout()
        {
            // Arrange
            var repoFake = new TramiteRepositoryFake();
            var apiFake = new FakePostulantesApiService
            {
                ResultadoConfigurado = new ResultadoApiPostulantes
                {
                    Exito = false,
                    MensajeError = "Timeout: El servidor tardó demasiado en responder."
                }
            };
            var vm = new ListaPostulantesViewModel(apiFake, repoFake);

            // Act
            vm.CargarDatosCommand.Execute(null);

            // Assert
            Assert.Empty(vm.Postulantes);
            Assert.False(vm.EstaCargando);
            Assert.Equal("Timeout: El servidor tardó demasiado en responder.", vm.MensajeEstado);
        }
    }
}