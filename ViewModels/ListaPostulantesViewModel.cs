using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Moviles2.Interfaces;
using Moviles2.Models;
using Moviles2.Services;

namespace Moviles2.ViewModels
{
    public class ListaPostulantesViewModel : BindableObject
    {
        private readonly IPostulantesApiService _postulantesApiService;
        private readonly ITramiteRepository _tramiteRepository;
        private string _mensajeEstado = "Cargando datos locales...";
        private bool _estaCargando;

        private List<TramiteVigilador> _todosLosPostulantes = new();
        public ObservableCollection<TramiteVigilador> Postulantes { get; } = new();

        public string MensajeEstado
        {
            get => _mensajeEstado;
            set { _mensajeEstado = value; OnPropertyChanged(); }
        }

        public bool EstaCargando
        {
            get => _estaCargando;
            set { _estaCargando = value; OnPropertyChanged(); }
        }

        public ICommand CargarDatosCommand { get; }
        public ICommand SeleccionarPostulanteCommand { get; }
        public ICommand FiltrarPresentadosCommand { get; }
        public ICommand FiltrarEnTramiteCommand { get; }
        public ICommand MostrarTodosCommand { get; }

        public ListaPostulantesViewModel(
            IPostulantesApiService postulantesApiService,
            ITramiteRepository tramiteRepository)
        {
            _postulantesApiService = postulantesApiService;
            _tramiteRepository = tramiteRepository;

            CargarDatosCommand = new Command(async () => await ObtenerPostulantesAsync());
            SeleccionarPostulanteCommand = new Command<TramiteVigilador>(async (p) => await IrADetalleAsync(p));

            FiltrarPresentadosCommand = new Command(() => AplicarFiltro("Presentado"));
            FiltrarEnTramiteCommand = new Command(() => AplicarFiltro("En Trámite"));
            MostrarTodosCommand = new Command(() => AplicarFiltro("Todos"));
        }

        // Se ejecuta automáticamente al entrar a la pantalla
        public async Task CargarLocalesAsync()
        {
            Postulantes.Clear();
            _todosLosPostulantes.Clear();

            try
            {
                var tramiteLocal = await _tramiteRepository.ObtenerTramiteAsync();

                if (tramiteLocal != null && !string.IsNullOrWhiteSpace(tramiteLocal.NombreSolicitante))
                {
                    _todosLosPostulantes.Add(tramiteLocal);
                    Postulantes.Add(tramiteLocal);
                    MensajeEstado = "Mostrando trámite local. Presioná 'Cargar Datos API' para sumar los de internet.";
                }
                else
                {
                    MensajeEstado = "No hay trámites locales guardados. Presioná 'Cargar Datos API'.";
                }
            }
            catch (Exception ex)
            {
                MensajeEstado = $"Error al leer SQLite: {ex.Message}";
            }
        }

        // Se ejecuta al tocar el botón "Cargar Datos API"
        private async Task ObtenerPostulantesAsync()
        {
            EstaCargando = true;

            try
            {
                // Recargamos locales primero para evitar duplicados si apretás el botón dos veces
                await CargarLocalesAsync();

                MensajeEstado = "Acoplando datos desde la API...";

                ResultadoApiPostulantes resultado = await _postulantesApiService.ObtenerPostulantesAsync();

                if (!resultado.Exito)
                {
                    MensajeEstado = resultado.MensajeError;
                    return;
                }

                var rnd = new Random();
                foreach (var item in resultado.Postulantes)
                {
                    var tramite = new TramiteVigilador
                    {
                        NombreSolicitante = item.Name,
                        TieneDNI = true,
                        TieneBiometricos = rnd.Next(2) == 0,
                        TieneSecundario = rnd.Next(2) == 0,
                        TieneCurso = rnd.Next(2) == 0,
                        TieneReincidencia = rnd.Next(2) == 0
                    };

                    if (tramite.RequisitosCompletos())
                    {
                        tramite.EstaPresentado = true;
                        tramite.AprobarHabilitacion();
                    }

                    _todosLosPostulantes.Add(tramite);
                    Postulantes.Add(tramite);
                }

                MensajeEstado = $"Éxito: {_todosLosPostulantes.Count} trámites totales (Local + API).";
            }
            catch (Exception ex)
            {
                MensajeEstado = $"Error inesperado: {ex.Message}";
            }
            finally
            {
                EstaCargando = false;
            }
        }

        private void AplicarFiltro(string estado)
        {
            Postulantes.Clear();
            foreach (var p in _todosLosPostulantes)
            {
                bool coincide = estado == "Todos" ||
                                (estado == "Presentado" && p.EstaPresentado) ||
                                (estado == "En Trámite" && !p.EstaPresentado);

                if (coincide)
                {
                    Postulantes.Add(p);
                }
            }
            MensajeEstado = $"Mostrando filtro: {estado} ({Postulantes.Count} resultados)";
        }

        private async Task IrADetalleAsync(TramiteVigilador postulanteSeleccionado)
        {
            if (postulanteSeleccionado == null) return;

            try
            {
                var parametros = new Dictionary<string, object>
                {
                    { "PostulanteElegido", postulanteSeleccionado }
                };
                await Shell.Current.GoToAsync("DetalleApiPage", parametros);
            }
            catch (Exception ex)
            {
                MensajeEstado = $"Error al abrir el detalle: {ex.Message}";
            }
        }
    }
}