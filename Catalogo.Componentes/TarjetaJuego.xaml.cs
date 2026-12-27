using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Catalogo.Componentes
{
    public partial class TarjetaJuego : UserControl
    {
        public event EventHandler<CarritoEventArgs>? AgregadoAlCarrito;

        private int _juegoId = 0;
        private string _titulo = "Sin título";
        private string _plataforma = "Multiplataforma";
        private decimal _precio = 0m;
        private string _caratula = string.Empty;

        public TarjetaJuego()
        {
            InitializeComponent();
        }

        [Category("Juego")]
        [Description("Identificador del juego.")]
        public int JuegoId { get => _juegoId; set => _juegoId = value; }

        [Category("Juego")]
        [Description("Título del juego.")]
        public string Titulo { get => _titulo; set { _titulo = value; txtTitulo.Text = value; } }

        [Category("Juego")]
        [Description("Plataforma del juego.")]
        public string Plataforma { get => _plataforma; set { _plataforma = value; txtPlataforma.Text = value; } }

        [Category("Juego")]
        [Description("Precio en euros.")]
        public decimal Precio { get => _precio; set { _precio = value; txtPrecio.Text = $"{value:0.00} €"; } }

        [Category("Juego")]
        [Description("Archivo de carátula.")]
        public string Caratula
        {
            get => _caratula;
            set
            {
                _caratula = value;
                if (string.IsNullOrWhiteSpace(value)) return;
                try
                {
                    string ruta = Path.Combine(AppContext.BaseDirectory, value);
                    var uri = File.Exists(ruta)
                        ? new Uri(ruta, UriKind.Absolute)
                        : new Uri($"pack://application:,,,/PortalVideojuegos;component/{value}", UriKind.Absolute);
                    imgCaratula.Source = new BitmapImage(uri);
                }
                catch { imgCaratula.Source = null; }
            }
        }

        private void BtnAnadir_Click(object sender, RoutedEventArgs e)
            => AgregadoAlCarrito?.Invoke(this, new CarritoEventArgs(JuegoId, Titulo, Plataforma, Precio));
    }
}