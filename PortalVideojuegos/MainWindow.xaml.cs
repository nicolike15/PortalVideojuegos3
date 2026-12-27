using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Windows;
using Catalogo.Componentes;

namespace PortalVideojuegos
{
    public partial class MainWindow : Window
    {
        private readonly List<CarritoEventArgs> _carrito = new();
        private readonly List<Juego> _juegos = new();
        private SpeechRecognitionEngine? _reconocedor;
        private readonly SpeechSynthesizer _voz = new();

        public MainWindow()
        {
            InitializeComponent();
            CargarCatalogo();
            InicializarVoz();
        }

        private void CargarCatalogo()
        {
            panelJuegos.Children.Clear();
            _juegos.Clear();
            _juegos.AddRange(DatabaseHelper.ObtenerJuegos());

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
            ActualizarResumenCarrito();
            Hablar($"Añadido {e.Titulo}");
        }

        private void ActualizarResumenCarrito()
        {
            decimal total = _carrito.Sum(x => x.Precio);
            txtCarritoResumen.Text = $"Carrito: {_carrito.Count} ({total:0.00} €)";
        }

        private void VerCarrito_Click(object sender, RoutedEventArgs e)
        {
            // Si aún no has creado CarritoWindow.xaml, deja este MessageBox
            // o sustitúyelo por: new CarritoWindow(_carrito) { Owner = this }.ShowDialog();
            decimal total = _carrito.Sum(x => x.Precio);
            string detalle = _carrito.Count == 0
                ? "El carrito está vacío."
                : string.Join("\n", _carrito.Select(x => $"• {x.Titulo} ({x.Plataforma}) - {x.Precio:0.00} €"));

            MessageBox.Show($"{detalle}\n\nTotal: {total:0.00} €", "Carrito", MessageBoxButton.OK, MessageBoxImage.Information);
            ActualizarResumenCarrito();
        }

        private void InicializarVoz()
        {
            try
            {
                _reconocedor = new SpeechRecognitionEngine();
                var choices = new Choices("añadir primero", "ver carrito");
                var grammar = new Grammar(new GrammarBuilder(choices));
                _reconocedor.LoadGrammar(grammar);
                _reconocedor.SetInputToDefaultAudioDevice();

                _reconocedor.SpeechRecognized += (_, args) =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        txtEstadoVoz.Text = $"Reconocido: {args.Result.Text}";
                        if (args.Result.Text == "añadir primero" && _juegos.Count > 0)
                        {
                            var j = _juegos[0];
                            Tarjeta_AgregadoAlCarrito(this, new CarritoEventArgs(j.Id, j.Titulo, j.Plataforma, j.Precio));
                        }
                        else if (args.Result.Text == "ver carrito")
                        {
                            VerCarrito_Click(this, new RoutedEventArgs());
                        }
                    });
                };

                _reconocedor.SpeechRecognitionRejected += (_, _) =>
                    Dispatcher.Invoke(() => txtEstadoVoz.Text = "Interacción no reconocida");

                _reconocedor.RecognizeAsync(RecognizeMode.Multiple);
            }
            catch
            {
                txtEstadoVoz.Text = "Voz no disponible en este equipo";
            }
        }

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