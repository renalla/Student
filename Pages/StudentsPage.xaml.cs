using Students.Classes;
using Students.DBModel;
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
    /// Логика взаимодействия для StudentsPage.xaml
    /// </summary>
    public partial class StudentsPage : Page
    {
        public StudentsPage()
        {
            InitializeComponent();
            Refresh(); // Вызываем метод для первоначальной загрузки данных
        }

        // Метод для обновления данных в ListView
        public void Refresh()
        {
            LvStud.ItemsSource = null; // Очищаем текущий источник
            // Загружаем студентов, включая связанные данные Group и Speciality
            LvStud.ItemsSource = ConnectionClass.connect.Students
                                .ToList();
        }

        // Обработчик для кнопки "Удалить"
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            // Получаем выбранного студента из DataContext кнопки
            var studentToDelete = (sender as Button).DataContext as DBModel.Students;

            if (studentToDelete != null)
            {
                // Запрос подтверждения удаления
                MessageBoxResult result = MessageBox.Show($"Вы действительно хотите удалить студента {studentToDelete.Surname} {studentToDelete.Name}?",
                                                          "Подтверждение удаления",
                                                          MessageBoxButton.YesNo,
                                                          MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Удаляем студента из контекста
                        ConnectionClass.connect.Students.Remove(studentToDelete);
                        // Сохраняем изменения в базе данных
                        ConnectionClass.connect.SaveChanges();

                        MessageBox.Show($"Студент {studentToDelete.Surname} {studentToDelete.Name} отчислен.", "Удаление успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                        Refresh(); // Обновляем список после удаления
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Обработчик для кнопки "Редактировать"
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            // Получаем выбранного студента из DataContext кнопки
            var studentToEdit = (sender as Button).DataContext as Students.DBModel.Students;

            if (studentToEdit != null)
            {
                // Переходим на страницу редактирования, передавая объект студента
                NavigationService.Navigate(new EditPage(studentToEdit));
            }
        }

        // Обработчик для кнопки "Добавить студента" (добавлена в XAML)
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            // Переходим на страницу добавления нового студента
            NavigationService.Navigate(new AddPage());
        }

        // Дополнительно: Если вы хотите обновлять список при возвращении на страницу
        // Можно переопределить метод OnNavigatedTo
       
    }
}
