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
using Students.Pages; // Добавляем доступ к папке со страницами

namespace Students.Window // Пространство имен должно соответствовать
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : System.Windows.Window // Указываем полное имя Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // При запуске окна открывается окно со страницей авторизации
            // MainFrame - это x:Name тега Frame из MainWindow.xaml
            MainFrame.Navigate(new AuthorizationPage());
        }
    }
}
