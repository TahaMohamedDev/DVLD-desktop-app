using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using My_DVLD_Project.Applications.ApplicationTypes;
using My_DVLD_Project.Applications.Local_Driving_License;
using My_DVLD_Project.Login;
using My_DVLD_Project.People;
using My_DVLD_Project.Tests.TestTypes;
using My_DVLD_Project.Users;

namespace My_DVLD_Project
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new frmListLocalDrivingLicenseApplications());
            Application.Run(new frmLoginScreen());
        }
    }
}
