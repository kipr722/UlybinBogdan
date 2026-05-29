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
using UlybinBogdan.DataApp;

namespace UlybinBogdan.Pages
{
    /// <summary>
    /// Interaction logic for Authorization.xaml
    /// </summary>
    public partial class Authorization : Page
    {
        static int error = 0;
        static int currentUserID = 0;
        public Authorization()
        {
            InitializeComponent();
        }

        private void ButtonEnter_Click(object sender, RoutedEventArgs e)
        {
            if (TBLogin.Text == "" || TBPassword.Password == "")
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            var user = ConnectObject.GetConnect().Users.FirstOrDefault(x => x.UserLogin == TBLogin.Text);

            if (user == null)
            {
                MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введенные данные");
                return;
            }

            if (currentUserID != user.UserID)
            {
                error = 0;
                currentUserID = user.UserID;
            }

            if (user.UserStatus == 1)
            {
                MessageBox.Show("Вы заблокированы.Обратитесь к администратору");
                return;
            }

            if (user.UserPassword != TBPassword.Password)
            {
                error++;

                if (error == 3)
                {
                    user.UserStatus = 1;
                    ConnectObject.GetConnect().SaveChanges();
                    MessageBox.Show("Вы заблокированы");
                    return;
                }

                MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введенные данные");
                return;
            }

            if (new CaptchaWindow(user).ShowDialog() != true)
            {
                return;
            }

            error = 0;
            currentUserID = 0;

            MessageBox.Show("Вы успешно авторизовались");

            if (user.UserRole == 1)

                FrameObject.s_frameMain.Navigate(new AdminPage());
            else
                FrameObject.s_frameMain.Navigate(new UserPage());
            
        }
    }
}
