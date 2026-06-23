using Students.Classes;
using Students.DBModel;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для EditPage.xaml
    /// </summary>
    public partial class EditPage : Page
    {
  
        private Students.DBModel.Students _currentStudent; // Экземпляр класса для дальнейшей работы с ним

        // Конструктор, который получает данные из другой страницы
        public EditPage(Students.DBModel.Students stud)
        {
            InitializeComponent();
            _currentStudent = stud; // Сохраняем переданного студента
            this.DataContext = _currentStudent; // Устанавливаем DataContext для привязки данных

            // Заполнение выпадающего списка группами
            CmbxGroup.ItemsSource = ConnectionClass.connect.Group.ToList();
            // Выбираем текущую группу студента в ComboBox
            CmbxGroup.SelectedItem = _currentStudent.Group;

            // Если вы используете DatePicker, а не TextBox для даты рождения:
            // DpBirthday.SelectedDate = _currentStudent.Date_Birthday;
        }

        // Обработчик для кнопки "Сохранить"
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            //var student = ConnectionClass.connect.Students.Where(x => x.ID_Stud == _currentStudent.Students);
            // Проверки на пустые поля
            if (string.IsNullOrWhiteSpace(TxtSurname.Text) ||
                string.IsNullOrWhiteSpace(TxtName.Text) ||
                string.IsNullOrWhiteSpace(TxtPatronumic.Text) ||
                CmbxGroup.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля (Фамилия, Имя, Отчество, Группа).", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                // Обновляем данные студента из полей формы
                _currentStudent.Surname = TxtSurname.Text;
                _currentStudent.Name = TxtName.Text;
                _currentStudent.Patronumic = TxtPatronumic.Text;
                _currentStudent.ID_Group = (CmbxGroup.SelectedItem as DBModel.Group).ID_Group;

                // Если вы используете DatePicker:
                // _currentStudent.Date_Birthday = DpBirthday.SelectedDate.GetValueOrDefault();

                // Сохраняем изменения в базе данных
                ConnectionClass.connect.SaveChanges();

                MessageBox.Show("Изменения сохранены", "Изменение данных", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack(); // Переход на предыдущую страницу
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчик для кнопки "Назад"
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack(); // Переход на предыдущую страницу
        }

        // Обработчик событий для выпадающего списка групп
        private void CmbxGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedGroup = CmbxGroup.SelectedItem as DBModel.Group;
            if (selectedGroup != null)
            {
                // Обновление специальности при выборе новой группы
                // Загружаем связанную специальность для выбранной группы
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
    }
}
