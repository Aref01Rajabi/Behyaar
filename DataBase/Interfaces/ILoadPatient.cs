using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataBase.Models;

namespace DataBase.Interfaces
{
    public interface ILoadPatient
    {
        ObservableCollection<PatientModel> LoadMethod();
    }
}
