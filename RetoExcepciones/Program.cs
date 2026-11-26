using System;

namespace RetoExcepciones
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Por favor, introduce tu edad: ");
                string entradaUsuario = Console.ReadLine().Trim();

                int edadUsuario = int.Parse(entradaUsuario);

                if (edadUsuario < 0 || edadUsuario > 120)
                {
                    throw new EdadInvalidaException("La edad debe estar entre 0 y 120 años");
                }

                Console.WriteLine($"Edad válida registrada: {edadUsuario} años");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Debes introducir un número válido");
            }
            catch (EdadInvalidaException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Proceso de validación finalizado");
            }

            Console.ReadKey();
        }
    }
}