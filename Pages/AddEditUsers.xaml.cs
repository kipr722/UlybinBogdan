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
    /// Interaction logic for AddEditUsers.xaml
    /// </summary>
    public partial class AddEditUsers : Page
    {
        User currentUser = new User();
        public AddEditUsers(User user = null)
        {
            InitializeComponent();

            if (user != null)
            {
                currentUser = user;
                TBLastName.Text = user.LastName;
                TBFirstName.Text = user.FirstName;
                TBPatronymic.Text = user.Patronymic;
                TBLogin.Text = user.UserLogin;
                TBPassword.Text = user.UserPassword;
                TBRole.Text = user.UserRole.ToString();
                TBStatus.Text = user.UserStatus.ToString();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (TBLogin.Text == "" || TBPassword.Text == "" || TBRole.Text == "")
            {
                MessageBox.Show("Введите логин, пароль, роль");
                return;
            } 
            
            var sameUser = ConnectObject.GetConnect().Users.FirstOrDefault(x => x.UserLogin == TBLogin.Text && x.UserID != currentUser.UserID);

            if (sameUser != null)
            {
                MessageBox.Show("Такой логин уже существует");
                return;
            }

            if (currentUser.UserID == 0)
            {
                currentUser.UserStatus = 2;
                ConnectObject.GetConnect().Users.Add(currentUser);
            }

            ConnectObject.GetConnect().SaveChanges();
            MessageBox.Show("Сохранено");
            FrameObject.s_frameMain.Navigate(new AdminPage());
        }

        private void ReturnButton_Click(object sender, RoutedEventArgs e)
        {
            FrameObject.s_frameMain.Navigate(new Pages.AdminPage());
        }
    }
}
