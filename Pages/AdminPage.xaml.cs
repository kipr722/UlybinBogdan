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
    /// Interaction logic for AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            DGUsers.ItemsSource = ConnectObject.GetConnect().Users.ToList();
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            FrameObject.s_frameMain.Navigate(new AddEditUsers());
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DGUsers.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            FrameObject.s_frameMain.Navigate(new AddEditUsers((User)DGUsers.SelectedItem));
        }

        private void ButtonUnblock_Click(object sender, RoutedEventArgs e)
        {
            if (DGUsers.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя");
                return;
            }

            User user = (User)DGUsers.SelectedItem;
            user.UserStatus = 2;
            ConnectObject.GetConnect().SaveChanges();
            MessageBox.Show("Пользователь разблокирован");
            DGUsers.ItemsSource = ConnectObject.GetConnect().Users.ToList();
        }

        private void ButtonReturn_Click(object sender, RoutedEventArgs e)
        {
            FrameObject.s_frameMain.Navigate(new Pages.Authorization());
        }
    }
}
