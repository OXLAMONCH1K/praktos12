using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Pract12Variant5
{
    public partial class MainWindow : Window
    {
        // Таймер нужен для обновления времени в строке состояния.
        private DispatcherTimer clockTimer;

        public MainWindow()
        {
            InitializeComponent();

            // При выборе другой вкладки меняется номер задачи в строке состояния.
            MainTabs.SelectionChanged += MainTabs_SelectionChanged;
        }

        // Устанавливаем начальные значения строки состояния и запускаем таймер.
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateTaskNumber();
            UpdateDateAndTime();

            clockTimer = new DispatcherTimer();
            clockTimer.Interval = TimeSpan.FromSeconds(1);
            clockTimer.Tick += ClockTimer_Tick;
            clockTimer.Start();
        }

        // Обновляем номер задачи при переключении вкладки.
        private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateTaskNumber();
        }

        private void UpdateTaskNumber()
        {
            if (MainTabs.SelectedIndex == 0)
            {
                StatusTaskText.Text = "Задача №1";
            }
            else
            {
                StatusTaskText.Text = "Задача №2";
            }
        }

        // Событие таймера вызывается один раз в секунду.
        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            UpdateDateAndTime();
        }

        private void UpdateDateAndTime()
        {
            DateTime now = DateTime.Now;
            StatusDateText.Text = now.ToString("dd.MM.yyyy");
            StatusTimeText.Text = now.ToString("HH:mm:ss");
        }

        // Рассчитываем объём и площадь поверхности параллелепипеда.
        private void CalculateBox_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtA.Text) ||
                string.IsNullOrWhiteSpace(txtB.Text) ||
                string.IsNullOrWhiteSpace(txtC.Text))
            {
                MessageBox.Show("Заполните все поля исходных данных.",
                                "Нет исходных данных",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtA.Focus();
                return;
            }

            double a;
            double b;
            double c;

            if (!double.TryParse(txtA.Text, out a) ||
                !double.TryParse(txtB.Text, out b) ||
                !double.TryParse(txtC.Text, out c))
            {
                MessageBox.Show("Введите числовые значения. Дробную часть отделяйте запятой.",
                                "Неверные данные",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtA.Focus();
                return;
            }

            if (a <= 0 || b <= 0 || c <= 0)
            {
                MessageBox.Show("Длины рёбер должны быть больше нуля.",
                                "Неверные данные",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtA.Focus();
                return;
            }

            double volume = Calculations.GetVolume(a, b, c);
            double surface = Calculations.GetSurfaceArea(a, b, c);

            txtVolume.Text = volume.ToString("0.##");
            txtSurface.Text = surface.ToString("0.##");

            // После нажатия кнопки фокус возвращается к первому исходному полю.
            txtA.Focus();
        }

        // Рассчитываем сумму и произведение цифр двузначного числа.
        private void CalculateNumber_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                MessageBox.Show("Введите двузначное число.",
                                "Нет исходных данных",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtNumber.Focus();
                return;
            }

            int number;
            if (!int.TryParse(txtNumber.Text, out number) || number < 10 || number > 99)
            {
                MessageBox.Show("Введите целое двузначное число от 10 до 99.",
                                "Неверные данные",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                txtNumber.Focus();
                return;
            }

            int sum = Calculations.GetDigitSum(number);
            int product = Calculations.GetDigitProduct(number);

            txtDigitSum.Text = sum.ToString();
            txtDigitProduct.Text = product.ToString();

            // После нажатия кнопки фокус возвращается к первому исходному полю.
            txtNumber.Focus();
        }

        // При изменении любого ребра очищаем старый результат.
        private void BoxInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtVolume.Clear();
            txtSurface.Clear();
        }

        // При изменении числа очищаем старые результаты.
        private void NumberInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtDigitSum.Clear();
            txtDigitProduct.Clear();
        }

        // Команды контекстного меню для исходных данных.
        private void ClearBoxInput_Click(object sender, RoutedEventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            txtA.Focus();
        }

        private void ClearNumberInput_Click(object sender, RoutedEventArgs e)
        {
            txtNumber.Clear();
            txtNumber.Focus();
        }

        // Команды контекстного меню для результата.
        private void ClearBoxResult_Click(object sender, RoutedEventArgs e)
        {
            txtVolume.Clear();
            txtSurface.Clear();
        }

        private void ClearNumberResult_Click(object sender, RoutedEventArgs e)
        {
            txtDigitSum.Clear();
            txtDigitProduct.Clear();
        }

        // Обработчик используется и кнопкой, и пунктом главного меню.
        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая работа №12, вариант 5.\n" +
                            "Программа решает две задачи: расчёт параллелепипеда " +
                            "и обработку двузначного числа.",
                            "О программе",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}