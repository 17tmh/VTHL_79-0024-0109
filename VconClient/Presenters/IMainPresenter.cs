using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VconClient.Views;

namespace VconClient.Presenters
{
    public interface IMainPresenter
    {
        public IMainView GetMainView();
    }
}
