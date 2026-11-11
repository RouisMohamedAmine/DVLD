using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;


namespace DVLD_BuisnessLayer
{
    public static class clsGlobal
    {
        public static clsUser CurrentUser {  get; set; }

        public static string keyPath = @"HKEY_CURRENT_USER\Software\DVLD_RememberMe";

    }
}
