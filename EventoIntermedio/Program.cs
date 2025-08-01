using System;

namespace EventosConDatos
{
    public class PedidoEventArgs : EventArgs
    {
        public string Producto { get; set; } 
        public int Cantidad { get; set; }

        public PedidoEventArgs(string producto, int cantidad)
        {
            Producto = producto;
            Cantidad = cantidad;
        }
    }

    public class Tienda
    {
        public event EventHandler<PedidoEventArgs> PedidoReaLizado;

        public void RealizarPedido(string producto, int cantidad)
        {
            Console.WriteLine("Tienda: Pedido realizado.");
            PedidoReaLizado?.Invoke(this, new PedidoEventArgs(producto, cantidad));

        }
    }
    public class Almacen
    {
        public void ProcesarPedido(object sender, PedidoEventArgs e)
        {
            Console.WriteLine($"Almacen: Preparando {e.Cantidad}  unidades del producto {e.Producto}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var tienda = new Tienda();
            var almacen = new Almacen();

            tienda.PedidoReaLizado += almacen.ProcesarPedido;

            tienda.RealizarPedido("laptos gaming", 5);

            Console.ReadKey();

        }
    }
}   