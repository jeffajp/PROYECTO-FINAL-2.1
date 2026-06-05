using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_FINAL_2._1
{
		class Producto
		{
			private string nombre;
			private double precio;

			public string Nombre
			{
				get { return nombre; }
			set { nombre = value; }
			}

			public double Precio
			{
				get { return precio; }
				set { precio = value; }
			}

			public Producto(string nombre, double precio)
			{
				Nombre = nombre;
				Precio = precio;
			}

			public void Mostrar()
			{
				Console.WriteLine($"{Nombre} - Q{Precio}");
			}
		}

		class Comida : Producto
		{
			public Comida(string nombre, double precio) : base(nombre, precio) { }
		}

		class Bebida : Producto
		{
			public Bebida(string nombre, double precio) : base(nombre, precio) { }
		}

		class Orden
		{
			private static int contador = 1;
			public int NumeroOrden { get; private set; }

			private Dictionary<Producto, int> items = new Dictionary<Producto, int>();

			public Orden()
			{
				NumeroOrden = contador++;
			}

			public void AgregarProducto(Producto p, int cantidad)
			{
				if (items.ContainsKey(p))
					items[p] += cantidad;
				else
					items[p] = cantidad;
			}

			public double CalcularTotal()
			{
				double total = 0;
				foreach (var item in items)
					total += item.Key.Precio * item.Value;
				return total;
			}

			public void MostrarOrden()
			{
				Console.WriteLine($"\n Orden #{NumeroOrden}:");
				foreach (var item in items)
					Console.WriteLine($"{item.Key.Nombre} x{item.Value} → Q{item.Key.Precio * item.Value}");
				Console.WriteLine($"TOTAL: Q{CalcularTotal()}");
			}
		}

		class Restaurante
		{
			private Dictionary<int, Producto> menu = new Dictionary<int, Producto>();
			private List<Orden> ventasDelDia = new List<Orden>();

			public void AgregarAlMenu(int codigo, Producto p)
			{
				menu[codigo] = p;
			}

			public void MostrarMenu()
			{
				Console.WriteLine("\n Menú disponible:");
				foreach (var item in menu)
				{
					Console.Write($"{item.Key}. ");
					item.Value.Mostrar();
				}
			}

			public void RegistrarVenta(Orden orden)
			{
				ventasDelDia.Add(orden);
				Console.WriteLine(" Venta registrada.");
			}

			public void MostrarVentasDelDia()
			{
				Console.WriteLine("\n Ventas del día:");
				double totalDia = 0;
				foreach (var orden in ventasDelDia)
				{
					orden.MostrarOrden();
					totalDia += orden.CalcularTotal();
				}
				Console.WriteLine($"TOTAL DEL DÍA: Q{totalDia}");
			}

			public Producto BuscarProducto(int codigo)
			{
				return menu.ContainsKey(codigo) ? menu[codigo] : null;
			}
		}

		internal class Program
		{
			static void Main(string[] args)
			{
				Restaurante restaurante = new Restaurante();

				
				restaurante.AgregarAlMenu(1, new Comida("Hamburguesa", 25));
				restaurante.AgregarAlMenu(2, new Bebida("Gaseosa", 10));
				restaurante.AgregarAlMenu(3, new Comida("Pizza", 40));
				restaurante.AgregarAlMenu(4, new Bebida("Agua", 5));
			    restaurante.AgregarAlMenu(5, new Comida("Pastel", 15));
			    restaurante.AgregarAlMenu(6, new Comida("alitas", 65));


				int opcion;
				Orden ultimaOrden = null;

				do
				{
					Console.Clear();
					Console.WriteLine("=== MENU DEL RESTAURANTE DE DOÑA SHENI ===");
					Console.WriteLine("1. Mostrar menú");
					Console.WriteLine("2. Crear orden");
					Console.WriteLine("3. Mostrar última orden");
					Console.WriteLine("4. Mostrar ventas del día");
					Console.WriteLine("5. Salir");

					if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = 0;

					switch (opcion)
					{
						case 1:
							restaurante.MostrarMenu();
							break;

					case 2:
						Orden orden = new Orden();
						int codigo;

						do
						{
							restaurante.MostrarMenu();
							Console.Write("Ingrese el código del producto (0 para terminar): ");
							codigo = int.Parse(Console.ReadLine());

							if (codigo == 0) break;

							Producto p = restaurante.BuscarProducto(codigo);

							if (p != null)
							{
								Console.Write("Cantidad: ");
								int cantidad = int.Parse(Console.ReadLine());
								orden.AgregarProducto(p, cantidad);
							}
							else
							{
								Console.WriteLine(" Producto no encontrado.");
							}

						} while (true);

						orden.MostrarOrden();
						restaurante.RegistrarVenta(orden);
						ultimaOrden = orden;
						break;

					case 3:
							if (ultimaOrden != null)
							{
								Console.WriteLine("\n Última orden registrada:");
								ultimaOrden.MostrarOrden();
							}
							else
								Console.WriteLine(" No hay órdenes registradas aún.");
							break;

						case 4:
							restaurante.MostrarVentasDelDia();
							break;

						case 5:
							Console.WriteLine(" Cerrando sistema...");
							break;

						default:
							Console.WriteLine("Opción inválida.");
							break;
					}

					Console.WriteLine("\nPresione ENTER para continuar...");
					Console.ReadLine();

				} while (opcion != 5);
			}
		}
	
}
