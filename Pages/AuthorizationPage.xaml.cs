using Students.Classes; // Доступ к ConnectionClass
using Students.DBModel; // Доступ к модели БД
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

namespace Students.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationPage.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        public AuthorizationPage()
        {
            InitializeComponent();
        }

        // Обработчик для кнопки "Войти"
        private void BtnAuth_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка на пустые поля
                if (string.IsNullOrEmpty(TxtLogin.Text) || string.IsNullOrEmpty(PsPassword.Password))
                {
                    MessageBox.Show("Пожалуйста, заполните логин и пароль!!!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return; // Выходим из метода, если поля пустые
                }

                // Получаем данные из БД
                // Используем лямбда-выражение для фильтрации по логину и паролю
                var loginData = ConnectionClass.connect.Login_Password_Stud
                                .Where(d => d.Login == TxtLogin.Text && d.Password == PsPassword.Password)
                                .FirstOrDefault();

                if (loginData != null)
                {
                    // Если логин и пароль найдены, ищем соответствующего студента
                    var student = ConnectionClass.connect.Students
                                    .FirstOrDefault(s => s.ID_Log_Pass_Stud == loginData.ID_Log_Pass_Stud);

                    if (student != null)
                    {
                        MessageBox.Show($"Добро пожаловать {student.Surname} {student.Name} {student.Patronumic}", "Авторизация прошла успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                        // Переход на страницу со студентами при успешной авторизации
                        NavigationService.Navigate(new StudentsPage());
                    }
                    else
                    {
                        MessageBox.Show("Студент не найден для данного логина.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Логин или пароль неверный!!!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик для кнопки "Закрыть"
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            // Закрывает главное окно приложения
            App.Current.MainWindow.Close();
        }
    }
}
