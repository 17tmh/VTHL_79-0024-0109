using System;
using System.Threading.Tasks;

namespace Vcon
{
    public interface IVconApp: IDisposable
    {
        void Init();
        void Run();
    }
}