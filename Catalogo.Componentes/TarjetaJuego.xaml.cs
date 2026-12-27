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
        [Category("Juego")]
        [Description("Se lanza al pulsar «Añadir al carrito», con los datos del juego.")]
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
        [DefaultValue(0)]
        public int JuegoId { get => _juegoId; set => _juegoId = value; }

        [Category("Juego")]
        [Description("Título del juego.")]
        [DefaultValue("Sin título")]
        public string Titulo { get => _titulo; set { _titulo = value; txtTitulo.Text = value; } }

        [Category("Juego")]
        [Description("Plataforma del juego.")]
        [DefaultValue("Multiplataforma")]
        public string Plataforma { get => _plataforma; set { _plataforma = value; txtPlataforma.Text = value; } }

        [Category("Juego")]
        [Description("Precio en euros.")]
        [DefaultValue(typeof(decimal), "0")]
        public decimal Precio { get => _precio; set { _precio = value; txtPrecio.Text = $"{value:0.00} €"; } }

        [Category("Juego")]
        [Description("Archivo de carátula.")]
        [DefaultValue("")]
        public string Caratula
        {
            get => _caratula;
            set
            {
                _caratula = value;
                if (string.IsNullOrWhiteSpace(value)) { imgCaratula.Source = null; return; }
                try
                {
                    string ruta = Path.Combine(AppContext.BaseDirectory, value);
                    imgCaratula.Source = File.Exists(ruta) ? new BitmapImage(new Uri(ruta, UriKind.Absolute)) : null;
                }
                catch (Exception ex) when (ex is IOException or NotSupportedException or UriFormatException)
                {
                    imgCaratula.Source = null;
                }
            }
        }

        private void BtnAnadir_Click(object sender, RoutedEventArgs e)
            => AgregadoAlCarrito?.Invoke(this, new CarritoEventArgs(JuegoId, Titulo, Plataforma, Precio));
    }
}