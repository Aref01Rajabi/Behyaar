using DataBase.Models;
using DetailinfoModule.Interface;
using DetailinfoModule.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DetailinfoModule.Services
{
    public class LoadCarePathService : ILoadCarePath
    {
        Brush forBrush = (Brush)new BrushConverter().ConvertFromString("#0a4042");
        Brush borderBrush = (Brush)new BrushConverter().ConvertFromString("#043638");
        public ObservableCollection<TreatmentStepModel> Load_CarePath(PatientModel patient)
        {


            var steps = new ObservableCollection<TreatmentStepModel>();
            int totalSteps = patient.Stages.Count;

            for (int i = 0; i < totalSteps; i++)
            {
                steps.Add(new TreatmentStepModel
                {
                    StepNumber = i + 1,
                    StepName = patient.Stages[i].ToString(),
                    ForeColor = (i + 1 == totalSteps) ? forBrush : Brushes.Aqua,
                    Visibility = (i + 1 == totalSteps) ? Visibility.Visible : Visibility.Collapsed,
                    StepIcon = new BitmapImage(new Uri(
                                $"/DetailInfoModule;component/Icons/{patient.Stages[i]}.png", UriKind.Relative))
                });
            }

            return steps;
        }
    }
}
