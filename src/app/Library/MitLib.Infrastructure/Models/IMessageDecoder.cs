namespace MitLib.Infrastructure.Models
{
    public interface IMessageDecoder
    {
        void OnDataReceived(byte[] bytes);
    }
}