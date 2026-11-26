namespace RetoInterfaces
{
    public interface IMediaPlayer
    {
        void Play();
        void Pause();
        void Stop();
        string GetCurrentTrack();
    }
}