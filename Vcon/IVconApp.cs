namespace Vcon
{
    public interface IVconApp : IDisposable
    {
        void Init();
        void Run();
    }
}