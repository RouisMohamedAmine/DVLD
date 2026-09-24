using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLDInterfaceLayer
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
            Application.Run(new frmLogin());
            //Application.Run(new frmNewLocalDrivingLicenceApplication());
            //Application.Run(new frmManageTestTypes());
            //Application.Run(new frmManageApplicationTypes());
            //Application.Run(new frmMain());
            //Application.Run(new frmManageUsers());
            //Application.Run(new frmAddEditUser());
            //Application.Run(new frmManagePeople());
            //Application.Run(new frmAddEdit());
            //Application.Run(new frmTest());
        }
    }
}
