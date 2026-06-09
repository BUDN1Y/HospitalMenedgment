using HospitalMenedgment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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

namespace HospitalMenedgment
{
    /// <summary>
    /// Логика взаимодействия для SelectedDayEdit.xaml
    /// </summary>
    public partial class SelectedDayEdit : Page, INotifyPropertyChanged
    {
        private readonly DemoHospitalContext _context;
        private string _date { get; set; }
        public string date { get => _date; set { _date = value; OnPropertyChanged(nameof(date)); } }

        private ObservableCollection<string> _doctors { get; set; }
        public ObservableCollection<string> doctors { get => _doctors; set { _doctors = value; OnPropertyChanged(nameof(doctors)); } }


        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private string[] _timeWorck = { "", "8:00", "9:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00", "18:00", "19:00", "20:00" };
        private string _selectedDoctor = "";
        private string[] _listDoctors = new string[11] { "", "", "", "", "", "", "", "", "", "", ""};
        private string[] _listDoctorsBufer = new string[11] { "", "", "", "", "", "", "", "", "", "", "" };
        private Button[,] _button = new Button[9, 13];
        private string[] dateRequestSQL = new string[3];
        private List<ResultDATW> _doctorsWorckBufer = new List<ResultDATW>();
        private List<ResultDATW> _doctorsWorck = new List<ResultDATW>();
        private List<allDoctorIdName> _idAndNameDoctor = new List<allDoctorIdName>();

        public SelectedDayEdit(string date)
        {
            InitializeComponent();
            DataContext = this;
            this.date = date;
            this.KeyDown += SelectedDayEdit_KeyDown;
            dateRequestSQL = date.Split(".");
            string firstEl = dateRequestSQL[0];
            string secondEl = dateRequestSQL[1];

            if(firstEl[0] == '0')
            {
                firstEl = firstEl.Substring(1);
                dateRequestSQL[0] = firstEl;
            }
            if (secondEl[0] == '0')
            {
                secondEl = secondEl.Substring(1);
                dateRequestSQL[1] = secondEl;
            }
            
            var optionsBuilder = new DbContextOptionsBuilder<DemoHospitalContext>();
            string connectionString = App.Configuration.GetConnectionString("DemoHospitalDb");
            optionsBuilder.UseSqlServer(connectionString);

            _context = new DemoHospitalContext(optionsBuilder.Options);

            AddElementUi();
        }

        private void SelectedDayEdit_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case System.Windows.Input.Key.Q:
                    string a = "";
                    for(int i = 0; i < _listDoctors.Length; i++)
                    {
                        a += $"{i} {_listDoctors[i]} \n";
                    } 
                    MessageBox.Show(a);
                    break;       
            }
        }

        private async Task AddElementUi()
        {
            var doctorsDb = await _context.Doctors.Select(x => new
            {
                Name = x.Name
            }).ToListAsync();

            List<string> doctors = new List<string>();
            for (int i = 0; i < doctorsDb.Count; i++)
            {
                doctors.Add(doctorsDb[i].Name);
            }
            DoctorsComboBox.ItemsSource = doctors;
            

            
            for (int i = 0; i < 10; i++)
            {
                MainPole.RowDefinitions.Add(new RowDefinition());
            }
            for (int i = 0; i < 13; i++)
            {
                if (i == 0)
                {
                    ColumnDefinition column = new ColumnDefinition();
                    column.Width = GridLength.Auto;
                    MainPole.ColumnDefinitions.Add(column);
                }
                MainPole.ColumnDefinitions.Add(new ColumnDefinition());
            }

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 14; j++)
                {
                    CreateBorder(i, j);
                }
            }

            for (int i = 1; i < _timeWorck.Length; i++)
            {
                TextBlock textBlock = new TextBlock();
                Grid.SetRow(textBlock, 0);
                Grid.SetColumn(textBlock, i);
                textBlock.Text = _timeWorck[i];
                MainPole.Children.Add(textBlock);
            }

            for (int i = 1; i < 10; i++)
            {
                for (int j = 1; j < 14; j++)
                {
                    Button button = new Button();
                    Grid.SetRow(button, i);
                    Grid.SetColumn(button, j);
                    button.Background = Brushes.White;
                    button.Click += Button_Click;
                    button.MouseRightButtonUp += Button_MouseRightButtonUp;
                   
                    MainPole.Children.Add(button);
                   _button[i - 1, j - 1] = button;
                }
            }

            GridSplitter gridSplitter = new GridSplitter();
            Grid.SetRowSpan(gridSplitter, 10);
            Grid.SetColumn(gridSplitter, 0);
            gridSplitter.Width = 2;
            gridSplitter.Background = Brushes.Red;
            MainPole.Children.Add(gridSplitter);

            var allDoctorIdName = await _context.Doctors.Select(x => new allDoctorIdName
            {
                id = x.Id,
                name = x.Name
            }).ToListAsync();

            _idAndNameDoctor = allDoctorIdName.ToList();

            var resultDoctorAndTimeWorck = await (from a in _context.DoctorSchedules
                           join b in _context.Doctors on a.DoctorId equals b.Id
                           where a.WorkDate.Year == int.Parse(dateRequestSQL[2]) && a.WorkDate.Month == int.Parse(dateRequestSQL[1]) && a.WorkDate.Day == int.Parse(dateRequestSQL[0])
                           select new DoctorWorkHoursDto
                           {
                               DoctorId = b.Id,
                               DoctorName = b.Name,
                               Specialization = b.Specialization,
                               WorkDate = a.WorkDate,
                               StartTime = a.StartTime,
                               EndTime = a.EndTime,
                           }).ToListAsync();
            var resultDATW = resultDoctorAndTimeWorck;

            var resultDoctorHoursWeek = await _context.DoctorSchedules
                .Where(x => x.WorkDate.Year == int.Parse(dateRequestSQL[2]) && x.WorkDate.Month == int.Parse(dateRequestSQL[1]))
                .Select(x => new
                {
                    x.DoctorId,
                    x.StartTime,
                    x.EndTime
                })
                .ToListAsync();

            var resultDHW = resultDoctorHoursWeek
                .GroupBy(x => x.DoctorId)
                .Select(g => new
                {
                    DoctorId = g.Key,
                    Totalhours = g.Sum(x => x.EndTime - x.StartTime)
                }).ToList();

            for (int i = 0; i < resultDATW.Count; i++)
            {
                ResultDATW doctorSchedule = new ResultDATW()
                {
                    DoctorId = resultDATW[i].DoctorId,
                    DoctorName = resultDATW[i].DoctorName,
                    WorkDate = resultDATW[i].WorkDate,
                    StartTime = (byte)resultDATW[i].StartTime,
                    EndTime = (byte)resultDATW[i].EndTime,
                    Totalhours = resultDHW[i].Totalhours 
                };
                _doctorsWorck.Add(doctorSchedule);
            }

            for (int i = 0; i < resultDATW.Count; i++)
            {
                ResultDATW doctorSchedule = new ResultDATW()
                {
                    DoctorId = resultDATW[i].DoctorId,
                    DoctorName = resultDATW[i].DoctorName,
                    WorkDate = resultDATW[i].WorkDate,
                    StartTime = (byte)resultDATW[i].StartTime,
                    EndTime = (byte)resultDATW[i].EndTime,
                    Totalhours = resultDHW[i].Totalhours
                };
                _doctorsWorckBufer.Add(doctorSchedule);
            }

            for (int i = 0; i < resultDATW.Count; i++)
            {
                TextBlock textBlock = new TextBlock();
                textBlock.Text = resultDATW[i].DoctorName;
                Grid.SetRow(textBlock, i + 1);
                Grid.SetColumn(textBlock, 0);
                _listDoctors[i + 1] = resultDATW[i].DoctorName;
                MainPole.Children.Add(textBlock);
                for (int j = resultDATW[i].StartTime; j <= resultDATW[i].EndTime; j++)
                {
                    _button[i, j - 8].Background = Brushes.Green;
                }
            }
            _listDoctorsBufer = _listDoctors.ToArray();
            
        
            string bb = "";
            foreach (var doctor in resultDHW)
            {
                bb += $" {doctor.DoctorId} {doctor.Totalhours} \n";
            }

           // MessageBox.Show(bb);

            string aa = "";
            foreach (var doctor in resultDATW)
            {
                aa += $" {doctor.DoctorId} {doctor.DoctorName} {doctor.Specialization} {doctor.WorkDate} {doctor.StartTime} {doctor.EndTime} \n";
            }

             //MessageBox.Show(aa);
        }

        private void BackImage_Click(object sender, MouseButtonEventArgs e)
        {
            MainPole.Children.Clear();
            App.mainFrame.GoBack();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            int row = Grid.GetRow(button);
            int column = 0;


            if (_listDoctors[row ] == "")               
            {
                
            }
            else if (_listDoctors[row ] != _selectedDoctor)
            {
                MessageBox.Show($"Выберите {_listDoctors[row ]}");
                return;
            }

            ClearCell(row, column);
            CreateBorder(row, column);

            if (_listDoctors.Contains(_selectedDoctor))
            {
                if (_selectedDoctor.IsNullOrEmpty())
                {
                    MessageBox.Show("Выберите доктора");
                    return;
                }
                else if (_listDoctors[row ] == _selectedDoctor)
                {

                }
                else
                {
                    MessageBox.Show($"Доктор: {_selectedDoctor} находится на другом месте");
                    return;
                }
            }
            else
            {
                _listDoctors[row ] = _selectedDoctor;

                var missingInDoctorsWorck = _listDoctors
                 .Where(doctor => !string.IsNullOrEmpty(doctor))
                 .Where(doctor => !_doctorsWorck.Any(x => doctor == x.DoctorName))
                 .ToList();
                if (missingInDoctorsWorck.Any())
                {
                    foreach (var doctorName in missingInDoctorsWorck)
                    {
                        var doctor = _idAndNameDoctor.FirstOrDefault(x => x.name == doctorName);

                        if (doctor != null)
                        {
                            DoctorSchedule doctorSchedule = new DoctorSchedule()
                            {
                                DoctorId = doctor.id,
                                WorkDate = DateOnly.Parse(date),
                                StartTime = 0,
                                EndTime = 0
                            };
                            _context.DoctorSchedules.Add(doctorSchedule);
                        }
                    }
                    _context.SaveChanges();
                }
            }


            TextBlock textBlock = new TextBlock();
            textBlock.Text = _selectedDoctor;
            Grid.SetRow(textBlock, row);
            Grid.SetColumn(textBlock, column);

            MainPole.Children.Add(textBlock);

            button.Background = Brushes.Green;

        }

        private void Button_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
           Button button = (Button)sender;
           int row = Grid.GetRow(button);
           bool grenButton = true;
           
            
           button.Background = Brushes.White;

           for (int i = 0; i < _button.GetLength(1); i++)
           {
                if ((_button[row - 1, i].Background as SolidColorBrush)?.Color == Colors.Green)
                {
                    grenButton = false;                 
                }
            }

            if (grenButton)
            {
                int column = 0;
                _listDoctors[row] = "";
                ClearCell(row, column);
                CreateBorder(row, column);
            }
        }

        private void CreateBorder(int row, int column)
        {
            Border border = new Border();
            Grid.SetRow(border, row);
            Grid.SetColumn(border, column);
            border.BorderBrush = Brushes.Black;
            border.BorderThickness = new Thickness(1);
            MainPole.Children.Add(border);
        }

        private void ClearCell(int row, int column)
        {
            var element = MainPole.Children.Cast<UIElement>().Where(x => Grid.GetRow(x) == row && Grid.GetColumn(x) == column).ToList();
            
            foreach (var cell in element)
            {
                MainPole.Children.Remove(cell);
            }
        }

        private void DoctorsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox comboBox = (ComboBox)sender;
            _selectedDoctor = (string)comboBox.SelectedValue;
        }

        private async void SaveEdit_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            _doctorsWorck.Clear();
            _doctorsWorckBufer.Clear();

            var resultDoctorAndTimeWorck = await(from a in _context.DoctorSchedules
                                                 join b in _context.Doctors on a.DoctorId equals b.Id
                                                 where a.WorkDate.Year == int.Parse(dateRequestSQL[2]) && a.WorkDate.Month == int.Parse(dateRequestSQL[1]) && a.WorkDate.Day == int.Parse(dateRequestSQL[0])
                                                 select new DoctorWorkHoursDto
                                                 {
                                                     DoctorId = b.Id,
                                                     DoctorName = b.Name,
                                                     Specialization = b.Specialization,
                                                     WorkDate = a.WorkDate,
                                                     StartTime = a.StartTime,
                                                     EndTime = a.EndTime,
                                                 }).ToListAsync();
            var resultDATW = resultDoctorAndTimeWorck;

            var resultDoctorHoursWeek = await _context.DoctorSchedules
                .Where(x => x.WorkDate.Year == int.Parse(dateRequestSQL[2]) && x.WorkDate.Month == int.Parse(dateRequestSQL[1]))
                .Select(x => new
                {
                    x.DoctorId,
                    x.StartTime,
                    x.EndTime
                })
                .ToListAsync();

            var resultDHW = resultDoctorHoursWeek
                .GroupBy(x => x.DoctorId)
                .Select(g => new
                {
                    DoctorId = g.Key,
                    Totalhours = g.Sum(x => x.EndTime - x.StartTime)
                }).ToList();

            for (int i = 0; i < resultDATW.Count; i++)
            {
                ResultDATW doctorSchedule = new ResultDATW()
                {
                    DoctorId = resultDATW[i].DoctorId,
                    DoctorName = resultDATW[i].DoctorName,
                    WorkDate = resultDATW[i].WorkDate,
                    StartTime = (byte)resultDATW[i].StartTime,
                    EndTime = (byte)resultDATW[i].EndTime,
                    Totalhours = resultDHW[i].Totalhours
                };
                _doctorsWorck.Add(doctorSchedule);
            }

            for (int i = 0; i < resultDATW.Count; i++)
            {
                ResultDATW doctorSchedule = new ResultDATW()
                {
                    DoctorId = resultDATW[i].DoctorId,
                    DoctorName = resultDATW[i].DoctorName,
                    WorkDate = resultDATW[i].WorkDate,
                    StartTime = (byte)resultDATW[i].StartTime,
                    EndTime = (byte)resultDATW[i].EndTime,
                    Totalhours = resultDHW[i].Totalhours
                };
                _doctorsWorckBufer.Add(doctorSchedule);
            }

            string[] asd = _listDoctorsBufer.Except(_listDoctors).ToArray();
            foreach (var doctor in _doctorsWorck)
            {
                if (asd.Contains(doctor.DoctorName))
                {
                    doctor.StartTime = 0;
                    doctor.EndTime = 0;
                }
            }

            foreach (string asd2 in asd)
            {
               // MessageBox.Show(asd2);
            }
           // MessageBox.Show("Dsadasd");


            for (int i = 1; i < _listDoctors.Length; i++)
            {
                if (_listDoctors[i].IsNullOrEmpty())
                {                   
                    continue;
                }
                foreach (var el in _doctorsWorck)
                {
                    var doctorToUpdate = _doctorsWorck.FirstOrDefault(el =>
                    el.DoctorName == _listDoctors[i] &&
                     !asd.Contains(el.DoctorName));

                    if (_listDoctors[i] == el.DoctorName && doctorToUpdate != null)
                    {
                        for(int j = 0; j <= _button.GetLength(1); j++)
                        {                          
                           if((_button[i - 1, j].Background as SolidColorBrush)?.Color == Colors.Green) //<- находит первый зеленый и возращает индекс с начало
                           {
                                el.StartTime = (byte)(j + 8);
                                for (int k = _button.GetLength(1) - 1; k >= 0; k--)                                          
                                {
                                    if ((_button[i - 1, k].Background as SolidColorBrush)?.Color == Colors.Green)//<- c конца
                                    {
                                        el.EndTime = (byte)(k + 8);
                                        break;
                                    }
                                }
                                break;
                           }                          
                        }
                    }
                }
            }

            

            int[] esAfter = new int[_doctorsWorck.Count];
            int[] esBefore = new int[_doctorsWorckBufer.Count];
            int[] answers = new int[_doctorsWorck.Count];

            for (int i = 0; i < _doctorsWorck.Count; i++)
            {
                if(_doctorsWorck[i].EndTime == _doctorsWorck[i].StartTime && _doctorsWorck[i].StartTime != _doctorsWorckBufer[i].StartTime && _doctorsWorck[i].EndTime != _doctorsWorckBufer[i].EndTime) //<-Проверяет если небыло до этого одного зленого квадрата
                {
                    esAfter[i] = 1;
                }
                else
                {     
                    esAfter[i] = _doctorsWorck[i].EndTime - _doctorsWorck[i].StartTime;
                }
            }

            for (int i = 0; i < _doctorsWorckBufer.Count; i++)
            {
                esBefore[i] = _doctorsWorckBufer[i].EndTime - _doctorsWorckBufer[i].StartTime;
            }
           
            for (int i = 0; i < Math.Max(esAfter.Length, esBefore.Length); i++)
            {
                answers[i] = esAfter[i] - esBefore[i];
                if (asd.Any(x => x == _doctorsWorck[i].DoctorName))
                {
                    answers[i] = ((_doctorsWorckBufer[i].EndTime - _doctorsWorckBufer[i].StartTime) + 1) * -1;
                }
            }

            for (int i = 0; i < _doctorsWorck.Count; i++)
            {
                _doctorsWorck[i].Totalhours = _doctorsWorck[i].Totalhours + answers[i];
            }

            foreach (var el in _doctorsWorck)
            {
                if(el.Totalhours > 40)
                {
                    MessageBox.Show($"Много часов у {el.DoctorName}: {el.Totalhours} часа");
                    for (int i = 0; i < _doctorsWorck.Count; i++)
                    {
                        _doctorsWorck[i].Totalhours = _doctorsWorckBufer[i].Totalhours;
                    }
                    return;
                }
            }

            string ccc = "";
            foreach (var doctor in answers)
            {
                ccc += $" {doctor} \n";
            }

            //MessageBox.Show(ccc);

            string cc = "";
            foreach (var doctor in _doctorsWorck)
            {
                cc += $" {doctor.DoctorId} {doctor.WorkDate} {doctor.StartTime} {doctor.EndTime} Общие {doctor.Totalhours} \n";
            }

            //MessageBox.Show(cc);

            string aa = "";
            foreach (var doctor in _doctorsWorckBufer)
            {
                aa += $" {doctor.DoctorId} {doctor.WorkDate} {doctor.StartTime} {doctor.EndTime} Общие {doctor.Totalhours} \n";
            }

           // MessageBox.Show(aa);

            var deleteData = _context.DoctorSchedules
           .Where(x => x.WorkDate == DateOnly.Parse(date)).ToList();

            _context.RemoveRange(deleteData);

            _context.SaveChanges();
           
            foreach(var el in _doctorsWorck)
            {
                DoctorSchedule doctorSchedule1 = new DoctorSchedule()
                {
                    DoctorId = el.DoctorId,
                    WorkDate = DateOnly.Parse(date),
                    StartTime = el.StartTime,
                    EndTime = el.EndTime
                };
                _context.DoctorSchedules.Add(doctorSchedule1);
                
            }
            _context.SaveChanges();

            _doctorsWorckBufer = _doctorsWorck.Select(d => new ResultDATW
            {
                DoctorId = d.DoctorId,
                DoctorName = d.DoctorName,
                WorkDate = d.WorkDate,
                StartTime = d.StartTime,
                EndTime = d.EndTime,
                Totalhours = d.Totalhours
            }).ToList();

            _listDoctorsBufer = _listDoctors.ToArray();
        }
    }
}
