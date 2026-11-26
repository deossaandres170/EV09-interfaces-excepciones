using System;

namespace Reto1_MediaPlayer
{
    public interface IMediaPlayer
    {
        void Play();
        void Pause();
        void Stop();
        string GetCurrentTrack();
    }

    public class MusicPlayer : IMediaPlayer
    {
        private string? current_track;
        private bool isPlaying;
        private bool isPaused;

        public void LoadTrack(string track_name)
        {
            if (string.IsNullOrWhiteSpace(track_name))
            {
                Console.WriteLine("[Aviso] El nombre de la pista no puede estar vacío.");
                return;
            }

            current_track = track_name.Trim();
            isPlaying = false;
            isPaused = false;
            Console.WriteLine($"[Cargada] Pista lista: '{current_track}'.");
        }

        public void Play()
        {
            if (string.IsNullOrEmpty(current_track))
            {
                Console.WriteLine("[Error] No hay ninguna pista cargada para reproducir.");
                return;
            }

            isPlaying = true;
            isPaused = false;
            Console.WriteLine($"[Reproduciendo] '{current_track}'.");
        }

        public void Pause()
        {
            if (!isPlaying || isPaused)
            {
                Console.WriteLine("[Aviso] Solo se puede pausar una pista que esté reproduciéndose.");
                return;
            }

            isPlaying = false;
            isPaused = true;
            Console.WriteLine($"[Pausada] '{current_track}'.");
        }

        public void Stop()
        {
            if (string.IsNullOrEmpty(current_track) || (!isPlaying && !isPaused))
            {
                Console.WriteLine("[Aviso] No hay reproducción activa para detener.");
                return;
            }

            isPlaying = false;
            isPaused = false;
            Console.WriteLine($"[Detenida] Se detuvo '{current_track}'.");
        }

        public string GetCurrentTrack()
        {
            return current_track ?? "Sin pista cargada";
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("=== PRUEBAS RETO 1: IMediaPlayer / MusicPlayer ===\n");

            IMediaPlayer playerContract = new MusicPlayer();
            MusicPlayer player = (MusicPlayer)playerContract;

            Console.WriteLine("--- Caso 1: Acciones sin pista cargada ---");
            Console.WriteLine($"Pista actual: {player.GetCurrentTrack()}");
            player.Play();
            player.Pause();
            player.Stop();

            Console.WriteLine("\n--- Caso 2: Cargar, reproducir, pausar, reanudar y detener ---");
            player.LoadTrack("Rara bien - Rupatrupa");
            Console.WriteLine($"Pista actual: {player.GetCurrentTrack()}");
            player.Play();
            player.Pause();
            player.Play();
            player.Stop();

            Console.WriteLine("\n--- Caso 3: Cambio de pista ---");
            player.LoadTrack("Segunda pista - Demo");
            Console.WriteLine($"Pista actual: {player.GetCurrentTrack()}");
            player.Play();
            player.Stop();
        }
    }
}