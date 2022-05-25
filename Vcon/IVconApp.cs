namespace Vcon
{
    public interface IVconApp : IDisposable
    {
        void Init(string logDir);
        void Run();
    }
}