using HospitalMenedgment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
using System.Xml;

namespace HospitalMenedgment
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page, INotifyPropertyChanged
    {
        private string _month{ get; set; }

        public string month { get => _month; set { _month = value; OnPropertyChanged(nameof(month)); } }

        private string _time { get; set; }

        public string time { get => _time; set { _time = value; OnPropertyChanged(nameof(time)); } }


        private bool _createCalendar = false;

        private readonly DemoHospitalContext _context;

        private DateOnly _selectedDate = DateOnly.FromDateTime(DateTime.Now);
        private DateOnly _currentDate = DateOnly.FromDateTime(DateTime.Now);
        private DateOnly _buferDate = DateOnly.FromDateTime(DateTime.Now);
        private DateTime _buferNumber;
        private DayOfWeek _nextNumber;

        private Grid _gridCalendar;

        public string[] weekday = { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" };
        public int[] numberWeekday = { 6, 0, 1, 2, 3, 4, 5, };

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }



        public MainPage()
        {
            InitializeComponent();

            _context = App.CreateDbContext();

            DataContext = this;
            month = DateTime.Now.ToString("MMMM");

            DateOnly now = DateOnly.FromDateTime(DateTime.Now);
            time = now.ToString();

            _buferNumber = new DateTime(_currentDate.Year, _currentDate.Month, 1);
            _nextNumber = _buferNumber.DayOfWeek;
            CreateCalendar();
        }

        private void CreateCalendar()
        {
            if (_createCalendar) 
            {
                MainPole.Children.Remove(_gridCalendar);
            }

            Grid gridCalendar = new Grid();
            
            Grid.SetRow(gridCalendar, 1);
            gridCalendar.Margin = new Thickness(10);
            gridCalendar.Background = Brushes.White;
            

            for(int i = 0; i < 8; i++)
            {
                gridCalendar.RowDefinitions.Add(new RowDefinition());
            }
            for (int i = 0; i < 7; i++)
            {
                gridCalendar.ColumnDefinitions.Add(new ColumnDefinition());
            }

            Image leftCursor = new Image() { Cursor = Cursors.Hand, Width = 20, Height = 20, Source = new BitmapImage(new Uri("/Resurse/LeftCursor.png", UriKind.Relative))};
            Grid.SetRow(leftCursor, 0);
            Grid.SetColumn(leftCursor, 1);
            leftCursor.MouseLeftButtonUp += LeftCursor_Click;
            gridCalendar.Children.Add(leftCursor);

            Image rightCursor = new Image() { Cursor = Cursors.Hand, Width = 20, Height = 20, Source = new BitmapImage(new Uri("/Resurse/RightCursor.png", UriKind.Relative)) };
            Grid.SetRow(rightCursor, 0);
            Grid.SetColumn(rightCursor, 5);
            rightCursor.MouseLeftButtonUp += RightCursor_Click;
            gridCalendar.Children.Add(rightCursor);

            Button backCurrenDate = new Button();
            Grid.SetColumn(backCurrenDate, 6);
            Grid.SetRow(backCurrenDate, 0);
            backCurrenDate.Width = 50;
            backCurrenDate.Height = 20;
            backCurrenDate.HorizontalAlignment = HorizontalAlignment.Left;
            backCurrenDate.VerticalAlignment = VerticalAlignment.Center;
            backCurrenDate.Content = "Вернуть";
            backCurrenDate.Background = Brushes.White;
            backCurrenDate.Click += backCurrenDate_Click;
            gridCalendar.Children.Add(backCurrenDate);


            StackPanel stackPanelRow0 = new StackPanel();
            Grid.SetRow(stackPanelRow0, 0);
            Grid.SetColumn(stackPanelRow0, 2);
            Grid.SetColumnSpan(stackPanelRow0, 3);
            stackPanelRow0.Orientation = Orientation.Horizontal;
            stackPanelRow0.HorizontalAlignment = HorizontalAlignment.Center;
            stackPanelRow0.VerticalAlignment = VerticalAlignment.Center;

            TextBlock monthTB = new TextBlock();          
            monthTB.Margin = new Thickness(0, 0, 25, 0);
            Binding monthBinding = new Binding("month");               //<- Создание TextBlock Название месеца(string)
            monthTB.SetBinding(TextBlock.TextProperty, monthBinding);
            stackPanelRow0.Children.Add(monthTB);

            TextBlock timeTB = new TextBlock();
            timeTB.Margin = new Thickness(25, 0, 0, 0);
            Binding timeBinding = new Binding("time");                   //<- Создание TextBlock число месяц год
            timeTB.SetBinding(TextBlock.TextProperty, timeBinding);                  
            stackPanelRow0.Children.Add(timeTB);

            gridCalendar.Children.Add(stackPanelRow0);

            for (int i = 1; i < 7; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Border border = new Border();
                    border.BorderBrush = Brushes.Black;
                    border.BorderThickness = new Thickness(1);

                    Grid.SetRow(border, i);
                    Grid.SetColumn(border, j);

                    gridCalendar.Children.Add(border);
                }
            }

            for (int i = 0; i < 7; i++)
            {
                TextBlock text = new TextBlock();
                text.Text = weekday[i];
                text.TextAlignment = TextAlignment.Center;
                text.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetRow(text, 1);
                Grid.SetColumn(text, i);
                gridCalendar.Children.Add(text);
            }
         
            int daysInMonth = DateTime.DaysInMonth(_selectedDate.Year, _selectedDate.Month);
            _buferDate = _selectedDate.AddMonths(-1); // <- Берется прошлый месяц от выбраного
            int buferDate = DateTime.DaysInMonth(_buferDate.Year, _buferDate.Month);
            int a = buferDate;
            int b = (int)_nextNumber;
            int number;
            
            
            bool newMonth = false;
            bool firstDays = true;
            if((int)_nextNumber == 1) //<- если понедельник
            {
                 number = 1;
                 firstDays = false;
            }
            else
            {
                number = (a - numberWeekday[b]) + 1; // <- Вычитается прошлый месяц от недели выбраной месеца (+1 корректирует дату) 

            }
            for (int i = 2; i < 8; i++)
                {
                    for (int j = 0; j < 7; j++)
                    {
                        if (firstDays && newMonth == false)
                        {
                            if (a >= number)
                            {
                                Button button = new Button();
                                button.Content = $"{number}";
                                button.Background = Brushes.Gray;
                                button.IsEnabled = false;
                                Grid.SetColumn(button, j);
                                Grid.SetRow(button, i);
                                button.Click += NumberCalendar_Click;
                                gridCalendar.Children.Add(button);
                                if (a == number)
                                {
                                    firstDays = false;
                                    number = 0;
                                }
                                number++;
                            }
                        }
                        else if (newMonth == false && firstDays == false)
                        {
                            if (number <= daysInMonth)
                            {
                                Button button = new Button();
                                button.Content = $"{number}";
                                button.Background = Brushes.White;
                                Grid.SetColumn(button, j);
                                Grid.SetRow(button, i);
                                button.Click += NumberCalendar_Click;
                                gridCalendar.Children.Add(button);
                                number++;
                            }
                            else if (number > daysInMonth)
                            {
                                newMonth = true;
                                number = 1;
                            }
                        }

                        if (newMonth)
                        {
                            Button button = new Button();
                            button.Content = $"{number}";
                            button.Background = Brushes.Gray;
                            button.IsEnabled = false;
                            Grid.SetColumn(button, j);
                            Grid.SetRow(button, i);
                            button.Click += NumberCalendar_Click;
                            gridCalendar.Children.Add(button);
                            number++;
                        }
                    }
                }  
            MainPole.Children.Add(gridCalendar);
            gridCalendar = _gridCalendar;
            _createCalendar = true;
        }  
        
        private async void NumberCalendar_Click(object sender, RoutedEventArgs e) //<- получения цифры у календаря при нажатий
        {
            Button button = (Button)sender;
            string number = button.Content.ToString();
            DateOnly date = new DateOnly(_selectedDate.Year, _selectedDate.Month, int.Parse(number));
            List<DoctorIdNames> doctorIdNames = await RequestDoctorIdNames();

            App.mainFrame.Navigate(new SelectedDayEdit(date.ToString(), doctorIdNames));
        }
        private async Task <List<DoctorIdNames>> RequestDoctorIdNames()
        {
            List<DoctorIdNames> doctorIdNames = await _context.Doctors.Select(x => new DoctorIdNames
            {
                id = x.Id,
                name = x.Name
            }).ToListAsync();

            return doctorIdNames;
        }

        private void LeftCursor_Click(object sender, MouseButtonEventArgs e) //<- стрелка влево
        {
            _selectedDate = _selectedDate.AddMonths(-1);
            _buferNumber = new DateTime(_selectedDate.Year, _selectedDate.Month, 1);
            _nextNumber = _buferNumber.DayOfWeek;
            time = _selectedDate.ToString();
            month = _selectedDate.ToString("MMMM");
            CreateCalendar();
        }

        private void RightCursor_Click(object sender, MouseButtonEventArgs e) //<- стрелка вправо
        {
            _selectedDate = _selectedDate.AddMonths(1);
            _buferNumber = new DateTime(_selectedDate.Year, _selectedDate.Month, 1);
            _nextNumber = _buferNumber.DayOfWeek;
            time = _selectedDate.ToString();
            month = _selectedDate.ToString("MMMM");
            CreateCalendar();
        }
        private void backCurrenDate_Click(object sender, RoutedEventArgs e) //<- Вернуть назад текущей месяц
        {
            _selectedDate = _currentDate;
            _buferNumber = new DateTime(_currentDate.Year, _currentDate.Month, 1);
            _nextNumber = _buferNumber.DayOfWeek;
            time = _currentDate.ToString();
            month = _currentDate.ToString("MMMM");
            CreateCalendar();
        }

        private void ButtonExitAcc_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();

            Window currentWindow = Window.GetWindow(this);
            currentWindow.Close();

            App.mainFrame.Content = null;
        }
    }
}
