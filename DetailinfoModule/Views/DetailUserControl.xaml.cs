using DataBase.Interfaces;
using DataBase.Models;
using DataBase.Services;
using System.Windows.Controls;

namespace DetailinfoModule.Views
{
    /// <summary>
    /// Interaction logic for DetailUserControl
    /// </summary>
    public partial class DetailUserControl : UserControl
    {
        public DetailUserControl(ILoadCarePathService loadPatient)
        {
            InitializeComponent();
        }
    }
}
