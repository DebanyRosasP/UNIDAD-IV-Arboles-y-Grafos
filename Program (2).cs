using System;

class Grafo
{
    private readonly string[] ciudades =
    {
        "Durango",
        "Gomez Palacio",
        "Lerdo",
        "Torreon",
        "Zacatecas"
    };

    private readonly int[,] matriz;
    private readonly int cantidad;

    public Grafo()
    {
        cantidad = ciudades.Length;
        matriz = new int[cantidad, cantidad];

        // Las distancias se expresan en kilometros.
        // El grafo es no dirigido.
        AgregarArista(0, 1, 120); // Durango - Gomez Palacio
        AgregarArista(1, 3, 120); // Gomez Palacio - Torreon
        AgregarArista(1, 2, 10);  // Gomez Palacio - Lerdo
        AgregarArista(2, 3, 115); // Lerdo - Torreon
        AgregarArista(0, 4, 300); // Durango - Zacatecas
        AgregarArista(4, 3, 300); // Zacatecas - Torreon
    }

    private void AgregarArista(int origen, int destino, int peso)
    {
        matriz[origen, destino] = peso;
        matriz[destino, origen] = peso;
    }

    public void MostrarCiudades()
    {
        Console.WriteLine("\nCIUDADES DISPONIBLES");
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine(i + " - " + ciudades[i]);
        }
    }

    public void MostrarGrafo()
    {
        Console.WriteLine("\n=== MATRIZ DE ADYACENCIA (KM) ===");
        Console.Write("             ");

        for (int i = 0; i < cantidad; i++)
        {
            Console.Write("{0,14}", ciudades[i]);
        }

        Console.WriteLine();

        for (int i = 0; i < cantidad; i++)
        {
            Console.Write("{0,-14}", ciudades[i]);

            for (int j = 0; j < cantidad; j++)
            {
                string valor = matriz[i, j] == 0
                    ? "-"
                    : matriz[i, j].ToString();

                Console.Write("{0,14}", valor);
            }

            Console.WriteLine();
        }
    }

    public void Dijkstra(int inicio, int destino)
    {
        if (inicio < 0 || inicio >= cantidad ||
            destino < 0 || destino >= cantidad)
        {
            Console.WriteLine("Selecciona ciudades validas.");
            return;
        }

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

            // Busca el vertice no visitado con menor distancia.
            for (int j = 0; j < cantidad; j++)
            {
                if (!visitado[j] && distancia[j] < menor)
                {
                    menor = distancia[j];
                    actual = j;
                }
            }

            // Ya no hay vertices alcanzables.
            if (actual == -1)
                break;

            if (actual == destino)
                break;

            visitado[actual] = true;

            // Actualiza las distancias de los vecinos.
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
            Console.WriteLine("\nNo existe una ruta entre esas ciudades.");
            return;
        }

        Console.WriteLine("\n=== RESULTADO DIJKSTRA ===");
        Console.WriteLine("Ciudad de origen: " + ciudades[inicio]);
        Console.WriteLine("Ciudad de destino: " + ciudades[destino]);
        Console.WriteLine("Distancia minima: " + distancia[destino] + " km");
        Console.Write("Ruta mas corta: ");

        MostrarRuta(anterior, destino);
        Console.WriteLine();
    }

    private void MostrarRuta(int[] anterior, int destino)
    {
        if (anterior[destino] != -1)
        {
            MostrarRuta(anterior, anterior[destino]);
            Console.Write(" -> ");
        }

        Console.Write(ciudades[destino]);
    }
}

class Program
{
    static void Main()
    {
        Grafo grafo = new Grafo();
        int opcion;

        do
        {
            Console.WriteLine("\n========== GRAFO Y DIJKSTRA ==========");
            Console.WriteLine("1. Mostrar grafo y matriz de adyacencia");
            Console.WriteLine("2. Buscar camino mas corto");
            Console.WriteLine("3. Salir");
            Console.Write("Selecciona una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opcion invalida. Escribe un numero.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    grafo.MostrarCiudades();
                    grafo.MostrarGrafo();
                    break;

                case 2:
                    grafo.MostrarCiudades();

                    Console.Write("\nNumero de la ciudad de origen: ");
                    if (!int.TryParse(Console.ReadLine(), out int origen) ||
                        origen < 0 || origen >= 5)
                    {
                        Console.WriteLine("Origen invalido.");
                        break;
                    }

                    Console.Write("Numero de la ciudad de destino: ");
                    if (!int.TryParse(Console.ReadLine(), out int destino) ||
                        destino < 0 || destino >= 5)
                    {
                        Console.WriteLine("Destino invalido.");
                        break;
                    }

                    grafo.Dijkstra(origen, destino);
                    break;

                case 3:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Selecciona una opcion del 1 al 3.");
                    break;
            }

        } while (opcion != 3);
    }
}
