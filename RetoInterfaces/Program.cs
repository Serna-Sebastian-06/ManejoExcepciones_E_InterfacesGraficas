using System;

namespace RetoInterfaces
{
    class Program
    {
        static void Main(string[] args)
        {
            MusicPlayer reproductor = new MusicPlayer();
            IMediaPlayer interfazReproductor = reproductor;

            // Estado inicial
            Console.WriteLine($"Estado inicial: {interfazReproductor.GetCurrentTrack()}");
            interfazReproductor.Play();
            Console.WriteLine("-----------------------------------------");

            // Cargar, reproducir, pausar y detener
            reproductor.LoadTrack("Pick Up Behind You - Five Finger Death Punch");
            Console.WriteLine($"Pista actual: {interfazReproductor.GetCurrentTrack()}");
            interfazReproductor.Play();
            interfazReproductor.Pause();
            interfazReproductor.Play();
            interfazReproductor.Stop();
            Console.WriteLine($"Pista después de detener: {interfazReproductor.GetCurrentTrack()}");

            Console.ReadKey();
        }
    }
}