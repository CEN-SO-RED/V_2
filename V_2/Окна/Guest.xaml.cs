using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using V_2.Окна;




namespace V_2.Окна
{
    public static class CurrentUser
    {
        public static string Login { get; set; }
        public static int Password { get; set; }
        public static string User_ID { get; set; }


    }
    public partial class Guest : Window
    {
        public Guest()
        {
        }

        public Guest(object context)
        {
            
        }
    }
}
