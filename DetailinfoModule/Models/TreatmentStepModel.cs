using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace DetailinfoModule.Models
{
    public class TreatmentStepModel
    {
        public int StepNumber { get; set; }
        public string StepName { get; set; }
        public Brush ForeColor { get; set; }
        public Visibility Visibility { get; set; }
        public ImageSource StepIcon { get; set; }
    }
}
