using DataBase.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase.Interfaces
{
    public interface ILoadCarePathService
    {
        ObservableCollection<TreatmentStepModel> Load_CarePath(PatientModel patient);
    }
}
