using System;

class Grafo
{
    private const int MAX = 5;
    private readonly string[] ciudades =
    {
        "Durango",
        "Gomez Palacio",
        "Lerdo",
        "Torreon",
        "Zacatecas"
    };

    private readonly int[,] matriz = new int[MAX, MAX];
    private int cantidad = MAX;

    public Grafo()
    {
        // Conexiones y distancias en kilometros.
        AgregarArista(0, 1, 220); // Durango - Gomez Palacio
        AgregarArista(1, 2, 10);  // Gomez Palacio - Lerdo
        AgregarArista(1, 3, 20);  // Gomez Palacio - Torreon
        AgregarArista(0, 4, 290); // Durango - Zacatecas
        AgregarArista(4, 3, 310); // Zacatecas - Torreon
        AgregarArista(2, 3, 15);  // Lerdo - Torreon
    }

    public void AgregarArista(int origen, int destino, int peso)
    {
        matriz[origen, destino] = peso;
        matriz[destino, origen] = peso;
    }

    public void MostrarCiudades()
    {
        Console.WriteLine("\nCiudades disponibles:");
        for (int i = 0; i < cantidad; i++)
            Console.WriteLine(i + " - " + ciudades[i]);
    }

    public void MostrarGrafo()
    {
        Console.WriteLine("\n=== MATRIZ DE ADYACENCIA ===");
        Console.Write("      ");
        for (int i = 0; i < cantidad; i++)
            Console.Write(ciudades[i].PadRight(16));
        Console.WriteLine();

        for (int i = 0; i < cantidad; i++)
        {
            Console.Write(ciudades[i].PadRight(6));
            for (int j = 0; j < cantidad; j++)
                Console.Write(matriz[i, j].ToString().PadRight(16));
            Console.WriteLine();
        }

        Console.WriteLine("\nUn 0 indica que no existe una conexion directa.");
    }

    public void Dijkstra(int inicio, int destino)
    {
        int[] distancia = new int[cantidad];
        bool[] visitado = new bool[cantidad];
        int[] anterior = new int[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            distancia[i] = int.MaxValue;
            anterior[i] = -1;
        }

        distancia[inicio] = 0;

        for (int i = 0; i < cantidad; i++)
        {
            int actual = -1;
            int menor = int.MaxValue;

            for (int j = 0; j < cantidad; j++)
            {
                if (!visitado[j] && distancia[j] < menor)
                {
                    menor = distancia[j];
                    actual = j;
                }
            }

            if (actual == -1)
                break;

            visitado[actual] = true;

            for (int j = 0; j < cantidad; j++)
            {
                if (matriz[actual, j] > 0 && !visitado[j])
                {
                    int nuevaDistancia = distancia[actual] + matriz[actual, j];

                    if (nuevaDistancia < distancia[j])
                    {
                        distancia[j] = nuevaDistancia;
                        anterior[j] = actual;
                    }
                }
            }
        }

        if (distancia[destino] == int.MaxValue)
        {
            Console.WriteLine("No existe una ruta entre esas ciudades.");
            return;
        }

        Console.WriteLine("\n=== RESULTADO DIJKSTRA ===");
        Console.WriteLine("Distancia minima: " + distancia[destino] + " km");
        Console.Write("Ruta: ");
        MostrarRuta(anterior, destino);
        Console.WriteLine();
    }

    private void MostrarRuta(int[] anterior, int destino)
    {
        if (anterior[destino] != -1)
            MostrarRuta(anterior, anterior[destino]);

        Console.Write(ciudades[destino] + " ");
    }
}

class Program
{
    static void Main()
    {
        Grafo grafo = new Grafo();
        int opcion, origen, destino;

        do
        {
            Console.WriteLine("\n=== GRAFO Y DIJKSTRA ===");
            Console.WriteLine("1. Mostrar grafo");
            Console.WriteLine("2. Buscar camino mas corto");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opcion invalida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    grafo.MostrarGrafo();
                    break;

                case 2:
                    grafo.MostrarCiudades();

                    Console.Write("\nCiudad de origen (numero): ");
                    if (!int.TryParse(Console.ReadLine(), out origen))
                    {
                        Console.WriteLine("Origen invalido.");
                        break;
                    }

                    Console.Write("Ciudad de destino (numero): ");
                    if (!int.TryParse(Console.ReadLine(), out destino))
                    {
                        Console.WriteLine("Destino invalido.");
                        break;
                    }

                    if (origen >= 0 && origen < 5 &&
                        destino >= 0 && destino < 5)
                    {
                        grafo.Dijkstra(origen, destino);
                    }
                    else
                    {
                        Console.WriteLine("Seleccione una ciudad valida.");
                    }
                    break;

                case 3:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opcion invalida.");
                    break;
            }
        } while (opcion != 3);
    }
}
