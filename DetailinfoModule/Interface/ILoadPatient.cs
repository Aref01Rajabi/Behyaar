using DetailinfoModule.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetailinfoModule.Interface
{
    public interface ILoadPatient
    {
        PatientModel
                Load_Patient();
    }
}
