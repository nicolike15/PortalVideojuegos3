using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using Catalogo.Componentes;

namespace PortalVideojuegos
{
    /// <summary>Muestra los juegos del carrito y permite quitar uno o vaciarlo.</summary>
    public partial class CarritoWindow : Window
    {
        private readonly ObservableCollection<CarritoEventArgs> _carrito;

        public CarritoWindow(ObservableCollection<CarritoEventArgs> carrito)
        {
            InitializeComponent();
            _carrito = carrito;
            listaCarrito.ItemsSource = _carrito;
            _carrito.CollectionChanged += Carrito_CollectionChanged;
            Closed += (_, _) => _carrito.CollectionChanged -= Carrito_CollectionChanged;
            ActualizarTotal();
        }

        private void Carrito_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => ActualizarTotal();

        private void ActualizarTotal() => txtTotal.Text = $"Total: {_carrito.Sum(x => x.Precio):0.00} €";

        private void Quitar_Click(object sender, RoutedEventArgs e)
        {
            if (listaCarrito.SelectedIndex < 0)
            {
                MessageBox.Show(this, "Seleccione el juego que quiere quitar.", "Carrito", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _carrito.RemoveAt(listaCarrito.SelectedIndex);
        }

        private void Vaciar_Click(object sender, RoutedEventArgs e) => _carrito.Clear();

        private void Cerrar_Click(object sender, RoutedEventArgs e) => Close();
    }
}
