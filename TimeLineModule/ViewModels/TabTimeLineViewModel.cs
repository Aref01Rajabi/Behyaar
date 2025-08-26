using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Commands;
using Prism.Mvvm;

namespace TimeLineModule.ViewModels
{
    public class TabTimeLineViewModel : BindableBase
    {
        private string _message;
        public string Message
        {
            get { return _message; }
            set { SetProperty(ref _message, value); }
        }

        public TabTimeLineViewModel()
        {
            Message = "View A from your Prism Module";
        }
    }
}
