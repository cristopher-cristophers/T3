using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Producto
    {
        public string nombre;
        public int cantidad;
        public double precio;
        public double subtotal;

        public void CalcularSubtotal()
        {
            subtotal = cantidad * precio;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Producto[] productos = new Producto[5];
            int contador = 0;
            int opcion = 0;
            do
            {
                Console.WriteLine("\n==== MENU DE VENTAS ====");
                Console.WriteLine("1. Registrar producto");
                Console.WriteLine("2. Mostrar productos");
                Console.WriteLine("3. Buscar producto");
                Console.WriteLine("4. Modificar precio");
                Console.WriteLine("5. Salir");
                Console.Write("Elija una opción: ");
                opcion = int.Parse(Console.ReadLine());
                if (opcion == 1)
                {
                    if (contador < 5)
                    {
                        productos[contador] = new Producto();
                        Console.Write("Ingrese nombre: ");
                        productos[contador].nombre = Console.ReadLine();
                        Console.Write("Ingrese cantidad: ");
                        productos[contador].cantidad = int.Parse(Console.ReadLine());
                        Console.Write("Ingrese precio unitario: ");
                        productos[contador].precio = double.Parse(Console.ReadLine());
                        productos[contador].CalcularSubtotal();
                        contador++;
                        Console.WriteLine("Producto guardado con éxito!");
                    }
                    else
                    {
                        Console.WriteLine("Ya no se pueden registrar más productos.");
                    }
                }
                else if (opcion == 2)
                {
                    double total = 0;
                    Console.WriteLine("\n=== LISTA DE PRODUCTOS ===");
                    for (int i = 0; i < contador; i++)
                    {
                        Console.WriteLine($"{i + 1}. {productos[i].nombre} - Cant: {productos[i].cantidad} - Precio: {productos[i].precio} - Subtotal: {productos[i].subtotal}");
                        total += productos[i].subtotal;
                    }
                    Console.WriteLine($"Total general: {total}");
                }
                else if (opcion == 3)
                {
                    Console.Write("Ingrese nombre a buscar: ");
                    string buscar = Console.ReadLine();
                    bool encontrado = false;
                    for (int i = 0; i < contador; i++)
                    {
                        if (productos[i].nombre.ToLower() == buscar.ToLower())
                        {
                            Console.WriteLine($"Encontrado -> {productos[i].nombre}, Cantidad: {productos[i].cantidad}, Precio: {productos[i].precio}, Subtotal: {productos[i].subtotal}");
                            encontrado = true;
                            break;
                        }
                    }
                    if (!encontrado)
                    {
                        Console.WriteLine("Producto no encontrado.");
                    }
                }
                else if (opcion == 4)
                {
                    Console.Write("Ingrese nombre del producto a modificar: ");
                    string modificar = Console.ReadLine();
                    bool modificado = false;
                    for (int i = 0; i < contador; i++)
                    {
                        if (productos[i].nombre.ToLower() == modificar.ToLower())
                        {
                            Console.Write("Nuevo precio: ");
                            productos[i].precio = double.Parse(Console.ReadLine());
                            productos[i].CalcularSubtotal();
                            Console.WriteLine("Precio actualizado correctamente!");
                            modificado = true;
                            break;
                        }
                    }
                    if (!modificado)
                    {
                        Console.WriteLine("No se encontró el producto.");
                    }
                }
                else if (opcion == 5)
                {
                    Console.WriteLine("Gracias por usar el sistema.");
                }
                else
                {
                    Console.WriteLine("Opción no válida.");
                }
            } while (opcion != 5);
        }
    }
}
