using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Prism.Commands;
using Prism.Mvvm;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;
using DataBase.Models;

namespace TabTimeLineModule.ViewModels
{
    public class TabTimeLineViewModel : BindableBase
    {
        //private ObservableCollection<AppointmentModelForScheduleView> _appointmentForScheduleView;
        //public ObservableCollection<AppointmentModelForScheduleView> AppointmentsForScheduleView
        //{
        //    get
        //    {
        //        if (_appointmentForScheduleView == null)
        //        {
        //            _appointmentForScheduleView = CreateAppointment();
        //        }
        //        return _appointmentForScheduleView;
        //    }
        //}

        //private ObservableCollection<AppointmentModelForScheduleView> CreateAppointment()
        //{
        //    var a1 = new AppointmentModelForScheduleView()
        //    {
        //        Subject = "Task 1",
        //        StartTime = DateTime.Now.AddHours(1),
        //        EndTime = DateTime.Now.AddHours(2),
        //        Location = "Location 1"
        //    };
            

        //    var a2 = new AppointmentModelForScheduleView
        //    {
        //        Subject = "Task 2",
        //        StartTime = DateTime.Today.AddHours(2),
        //        EndTime = DateTime.Today.AddHours(3),
        //        Location = "Location 2"
        //    };

        //    var a3 = new AppointmentModelForScheduleView
        //    {
        //        Subject = "Task 3",
        //        StartTime = DateTime.Today.AddHours(3),
        //        EndTime = DateTime.Today.AddHours(5),
        //        Location = "Location 3"
        //    };

        //        AppointmentsForScheduleView.Add(a1);
        //        AppointmentsForScheduleView.Add(a2);
        //        AppointmentsForScheduleView.Add(a3);

        //    return AppointmentsForScheduleView;
        //}
    }
}


