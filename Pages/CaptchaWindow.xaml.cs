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
using UlybinBogdan.DataApp;

namespace UlybinBogdan.Pages
{
    /// <summary>
    /// Interaction logic for CaptchaWindow.xaml
    /// </summary>
    public partial class CaptchaWindow : Window
    {
        int error = 0;
        User user;

        public CaptchaWindow(User currentUser)
        {
            InitializeComponent();
            user = currentUser;
        }

        private void Image_Click(object sender, MouseButtonEventArgs e)
        {
            Image img = (Image)sender;
            int a = (Convert.ToInt32(img.Tag) + 90) % 360;
            img.Tag = a;
            img.RenderTransform = new RotateTransform(a);
        }

        private void ButtonCheck_Click(object sender, RoutedEventArgs e)
        {
            if (Convert.ToInt32(Img0.Tag) == 0 &&
                Convert.ToInt32(Img1.Tag) == 0 &&
                Convert.ToInt32(Img2.Tag) == 0 &&
                Convert.ToInt32(Img3.Tag) == 0)
            {
                DialogResult = true;
                return;
            }

            error++;

            if (error == 3)
            {
                user.UserStatus = 1;
                ConnectObject.GetConnect().SaveChanges();
                MessageBox.Show("Вы заблокированы");
                Close();
                return;
            }

            MessageBox.Show("Капча не пройдена");
            return;
        }
    }
}
