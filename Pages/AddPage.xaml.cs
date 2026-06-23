using Microsoft.Win32;
using Students.Classes;
using Students.DBModel;
using System;
using System.Collections.Generic;
using System.IO; // Для работы с файлами
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для AddPage.xaml
    /// </summary>
    public partial class AddPage : Page
    {
        private Students.DBModel.Students _newStudent = new Students.DBModel.Students();
        private Login_Password_Stud _newLoginPass = new Login_Password_Stud();
        private byte[] _photoBytes; // Для хранения байтов фотографии

        public AddPage()
        {
            InitializeComponent();
            this.DataContext = _newStudent; // Устанавливаем DataContext для привязки, если нужно

            CmbxGroup.ItemsSource = ConnectionClass.connect.Group.ToList();

            // Генерируем логин и пароль при инициализации страницы
            TxtLogin.Text = GenerationLoginPassword(6); // Например, 6 символов
            TxtPassword.Text = GenerationLoginPassword(8); // Например, 8 символов
        }

        // Метод для генерации случайного логина/пароля
        private string GenerationLoginPassword(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        // Обработчик для кнопки "Выбрать фото"
        private void BtnAddImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg;*.gif)|*.png;*.jpeg;*.jpg;*.gif|All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _photoBytes = File.ReadAllBytes(openFileDialog.FileName); // Читаем файл в байты
                    IPicture.Source = new BitmapImage(new Uri(openFileDialog.FileName)); // Отображаем изображение
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Обработчик для кнопки "Добавить запись"
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            // Проверки на пустые поля
            if (string.IsNullOrWhiteSpace(TxtSurname.Text) ||
                string.IsNullOrWhiteSpace(TxtName.Text) ||
                string.IsNullOrWhiteSpace(TxtPatronumic.Text) ||
                CmbxGroup.SelectedItem == null ||
                DpBirthday.SelectedDate == null ||
                string.IsNullOrWhiteSpace(TxtLogin.Text) ||
                string.IsNullOrWhiteSpace(TxtPassword.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                // Заполняем данные для нового логина/пароля
                _newLoginPass.Login = TxtLogin.Text;
                _newLoginPass.Password = TxtPassword.Text;

                // Добавляем логин/пароль в контекст и сохраняем, чтобы получить ID
                ConnectionClass.connect.Login_Password_Stud.Add(_newLoginPass);
                ConnectionClass.connect.SaveChanges(); // Сохраняем, чтобы ID_Log_Pass_Stud сгенерировался
                // Заполняем данные для нового студента
                _newStudent.Surname = TxtSurname.Text;
                _newStudent.Name = TxtName.Text;
                _newStudent.Patronumic = TxtPatronumic.Text;
                _newStudent.Date_Bithday = DpBirthday.SelectedDate.GetValueOrDefault();
                _newStudent.ID_Group = (CmbxGroup.SelectedItem as DBModel.Group).ID_Group;
                _newStudent.ID_Log_Pass_Stud = _newLoginPass.ID_Log_Pass_Stud; // Присваиваем ID из только что созданной записи
                _newStudent.Photo = _photoBytes; // Присваиваем байты фотографии

                // Добавляем студента в контекст
                ConnectionClass.connect.Students.Add(_newStudent);
                ConnectionClass.connect.SaveChanges(); // Сохраняем изменения в БД

                MessageBox.Show($"Студент {TxtSurname.Text} {TxtName.Text} {TxtPatronumic.Text} добавлен.", "Добавление записи", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new StudentsPage()); // Переходим обратно на страницу со студентами
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик событий для выпадающего списка групп
        private void CmbxGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedGroup = CmbxGroup.SelectedItem as DBModel.Group;
            if (selectedGroup != null)
            {
                // Обновление специальности при выборе новой группы
                var speciality = ConnectionClass.connect.Speciality
                                .FirstOrDefault(s => s.ID_Speciality == selectedGroup.ID_Speciality);
                if (speciality != null)
                {
                    TxtSpec.Text = speciality.Name_Speciality;
                }
                else
                {
                    TxtSpec.Text = "Специальность не найдена";
                }
            }
        }

        // Обработчик для кнопки "Назад"
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack(); // Переход на предыдущую страницу
        }
    }
}
