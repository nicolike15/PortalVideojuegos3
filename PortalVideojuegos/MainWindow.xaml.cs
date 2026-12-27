using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Windows;
using Catalogo.Componentes;

namespace PortalVideojuegos
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<CarritoEventArgs> _carrito = new();
        private readonly List<Juego> _juegos = new();
        private SpeechRecognitionEngine? _reconocedor;
        private readonly SpeechSynthesizer _voz = new();
        private CarritoWindow? _ventanaCarrito;

        public MainWindow()
        {
            InitializeComponent();
            _carrito.CollectionChanged += (_, _) => ActualizarResumenCarrito();
            Closed += (_, _) => LimpiarVoz();
            CargarCatalogo();
            InicializarVoz();
        }

        private void CargarCatalogo()
        {
            panelJuegos.Children.Clear();
            _juegos.Clear();
            try
            {
                _juegos.AddRange(DatabaseHelper.ObtenerJuegos());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo cargar el catálogo desde MySQL: {ex.Message}", "Error de conexión", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            foreach (var juego in _juegos)
            {
                var tarjeta = new TarjetaJuego
                {
                    JuegoId = juego.Id,
                    Titulo = juego.Titulo,
                    Plataforma = juego.Plataforma,
                    Precio = juego.Precio,
                    Caratula = juego.Caratula
                };
                tarjeta.AgregadoAlCarrito += Tarjeta_AgregadoAlCarrito;
                panelJuegos.Children.Add(tarjeta);
            }

            ActualizarResumenCarrito();
        }

        private void Tarjeta_AgregadoAlCarrito(object? sender, CarritoEventArgs e)
        {
            _carrito.Add(e);
            Hablar($"Añadido {e.Titulo}");
        }

        private void ActualizarResumenCarrito()
        {
            decimal total = _carrito.Sum(x => x.Precio);
            txtCarritoResumen.Text = $"Carrito: {_carrito.Count} ({total:0.00} €)";
        }

        private void VerCarrito_Click(object sender, RoutedEventArgs e)
        {
            if (_ventanaCarrito != null)
            {
                _ventanaCarrito.Activate();
                return;
            }

            _ventanaCarrito = new CarritoWindow(_carrito) { Owner = this };
            _ventanaCarrito.Closed += (_, _) => _ventanaCarrito = null;
            _ventanaCarrito.Show();
        }

        private void InicializarVoz()
        {
            try
            {
                // Se usa el reconocedor en español instalado en Windows.
                var info = SpeechRecognitionEngine.InstalledRecognizers()
                    .FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "es");
                if (info == null)
                {
                    txtEstadoVoz.Text = "Voz no disponible: falta el reconocimiento de voz en español";
                    return;
                }

                _reconocedor = new SpeechRecognitionEngine(info);
                var ordenes = new Choices("añadir al carrito", "añadir primero", "ver carrito", "cerrar carrito", "vaciar carrito");
                _reconocedor.LoadGrammar(new Grammar(new GrammarBuilder(ordenes) { Culture = info.Culture }));
                _reconocedor.SetInputToDefaultAudioDevice();
                _reconocedor.SpeechRecognized += (_, args) =>
                    Dispatcher.BeginInvoke(() => EjecutarOrden(args.Result.Text, args.Result.Confidence));
                _reconocedor.SpeechRecognitionRejected += (_, _) => Dispatcher.BeginInvoke(MostrarNoReconocida);
                _reconocedor.RecognizeAsync(RecognizeMode.Multiple);
                txtEstadoVoz.Text = "Voz: escuchando...";
            }
            catch (Exception)
            {
                txtEstadoVoz.Text = "Voz no disponible en este equipo";
            }
        }

        private void EjecutarOrden(string orden, float confianza)
        {
            if (confianza < 0.6f)
            {
                MostrarNoReconocida();
                return;
            }

            txtEstadoVoz.Text = $"Reconocido: {orden}";
            switch (orden)
            {
                case "añadir al carrito":
                case "añadir primero":
                    if (_juegos.Count == 0) return;
                    // Añade el primer juego que aún no esté en el carrito.
                    var j = _juegos.FirstOrDefault(x => _carrito.All(c => c.JuegoId != x.Id)) ?? _juegos[0];
                    Tarjeta_AgregadoAlCarrito(this, new CarritoEventArgs(j.Id, j.Titulo, j.Plataforma, j.Precio));
                    break;
                case "ver carrito":
                    VerCarrito_Click(this, new RoutedEventArgs());
                    Hablar("Carrito abierto");
                    break;
                case "cerrar carrito":
                    _ventanaCarrito?.Close();
                    break;
                case "vaciar carrito":
                    _carrito.Clear();
                    Hablar("Carrito vacío");
                    break;
            }
        }

        private void MostrarNoReconocida() => txtEstadoVoz.Text = "Interacción no reconocida";

        private void Hablar(string texto)
        {
            try
            {
                _voz.SpeakAsyncCancelAll();
                _voz.SpeakAsync(texto);
            }
            catch
            {
                // Ignorar si no hay salida de audio
            }
        }

        private void CerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            LimpiarVoz();
            new LoginWindow().Show();
            Close();
        }

        private void CerrarAplicacion_Click(object sender, RoutedEventArgs e)
        {
            LimpiarVoz();
            Application.Current.Shutdown();
        }

        private void LimpiarVoz()
        {
            try
            {
                _reconocedor?.RecognizeAsyncStop();
                _reconocedor?.Dispose();
                _voz.Dispose();
            }
            catch
            {
                // Ignorar al cerrar
            }
        }
    }
}