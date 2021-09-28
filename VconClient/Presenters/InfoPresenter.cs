using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VconClient.Views;

namespace VconClient.Presenters
{
    public class InfoPresenter: IInfoPresenter
    {
        IInfoView _infoView;

        public InfoPresenter(IInfoView infoView)
        {
            _infoView = infoView;
        }

        public void ShowView()
        {
            _infoView.ShowUp();
        }
    }
}
