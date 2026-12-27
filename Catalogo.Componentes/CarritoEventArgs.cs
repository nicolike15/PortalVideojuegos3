using System;

namespace Catalogo.Componentes
{
    public class CarritoEventArgs : EventArgs
    {
        public int JuegoId { get; }
        public string Titulo { get; }
        public string Plataforma { get; }
        public decimal Precio { get; }

        public CarritoEventArgs(int juegoId, string titulo, string plataforma, decimal precio)
        {
            JuegoId = juegoId;
            Titulo = titulo;
            Plataforma = plataforma;
            Precio = precio;
        }
    }
}