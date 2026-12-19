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
using System.Windows.Navigation;
using System.Windows.Shapes;
using V_2.Окна;
using V_2.Помощь;




namespace V_2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Guest guestWindow = new Guest();
            guestWindow.Show();
            this.Close();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                ДЭ_ГореликEntities contextDb = new ДЭ_ГореликEntities();
                var _context = contextDb.User.FirstOrDefault(x => x.Login == UsernameTextBox.Text && x.Pasword == PasswordBox.Password);
                if (_context == null)
                {
                    MessageBox.Show("Такого пользователя нет");

                }
                else
                {
                    switch (_context.Role_ID)
                    {

                        case 1:
                            MessageBox.Show("Здрасте Администратор");

                            Admin mainForm = new Admin();
                            mainForm.Show();
                            break;
                        case 2:
                            MessageBox.Show("Приведствую Менеджер");

                            break;
                        case 3:
                            MessageBox.Show("Добро пожаловать в магазин");

                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка" + ex.Message.ToString() + "Критическая работа приложения!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
