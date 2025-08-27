using System.Collections.ObjectModel;
using System;
using System.Windows;
using Prism.Regions;
using TabTaskModule.Views;
using TabPatientModule.Views;
using TabTimeLineModule.Views;

namespace OisBehyaar.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //private readonly IRegionManager _regionManager;
        public MainWindow(IRegionManager regionManager)
        {
            InitializeComponent();
            //_regionManager = regionManager;
        }

        //private void Window_Loaded(object sender, RoutedEventArgs e)
        //{
        //    _regionManager.RequestNavigate("TabTaskRegion", nameof(TabTaskView));
        //    _regionManager.RequestNavigate("TabPatientRegion", nameof(TabPatientView));
        //    _regionManager.RequestNavigate("TabTimeLineRegion", nameof(TabTimeLineView));
        //}
    }
}
