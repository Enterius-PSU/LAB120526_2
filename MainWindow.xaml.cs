using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

public partial class MainWindow : Window
{
    private Triangle _triangle1;
    private Triangle _triangle2;

    public MainWindow()
    {
        InitializeComponent();

        try
        {
            _triangle1 = new Triangle(3.0, 4.0, 5.0);
            _triangle2 = new Triangle(5.0, 5.0, 6.0);

            UpdateInputFields();
            UpdateAllDisplays();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка инициализации: " + ex.Message, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void UpdateInputFields()
    {
        txtA1.Text = _triangle1.A.ToString();
        txtB1.Text = _triangle1.B.ToString();
        txtC1.Text = _triangle1.C.ToString();

        txtA2.Text = _triangle2.A.ToString();
        txtB2.Text = _triangle2.B.ToString();
        txtC2.Text = _triangle2.C.ToString();
    }

    private void UpdateTriangleDisplay(Triangle triangle, TextBlock info, TextBlock area, TextBlock perimeter, TextBlock boolBlock)
    {
        if (triangle == null)
        {
            info.Text = "Треугольник не задан.";
            area.Text = "";
            perimeter.Text = "";
            boolBlock.Text = "";
            return;
        }

        info.Text = triangle.ToString();

        double areaValue = -triangle;
        area.Text = "Площадь: " + areaValue.ToString("F2");

        double perimeterValue = triangle;
        perimeter.Text = "Периметр: " + perimeterValue.ToString("F2");

        bool exists = (bool)triangle;
        boolBlock.Text = "Существует (явное приведение к bool): " + exists;
    }

    private void UpdateAllDisplays()
    {
        UpdateTriangleDisplay(_triangle1, tbInfo1, tbArea1, tbPerimeter1, tbBool1);
        UpdateTriangleDisplay(_triangle2, tbInfo2, tbArea2, tbPerimeter2, tbBool2);
    }

    private Triangle CreateTriangleFromTextBoxes(TextBox a, TextBox b, TextBox c)
    {
        double sideA;
        double sideB;
        double sideC;

        if (!double.TryParse(a.Text, out sideA) ||
            !double.TryParse(b.Text, out sideB) ||
            !double.TryParse(c.Text, out sideC))
        {
            throw new ArgumentException("Все стороны должны быть числами.");
        }

        return new Triangle(sideA, sideB, sideC);
    }

    private void BtnUpdate1_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _triangle1 = CreateTriangleFromTextBoxes(txtA1, txtB1, txtC1);
            UpdateAllDisplays();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка обновления треугольника 1: " + ex.Message, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnUpdate2_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _triangle2 = CreateTriangleFromTextBoxes(txtA2, txtB2, txtC2);
            UpdateAllDisplays();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка обновления треугольника 2: " + ex.Message, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnCompareLess_Click(object sender, RoutedEventArgs e)
    {
        if (_triangle1 == null || _triangle2 == null)
        {
            MessageBox.Show("Оба треугольника должны быть созданы.", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            bool result = _triangle1 < _triangle2;
            MessageBox.Show("Результат сравнения (площадь 1 < площадь 2): " + result, "Сравнение",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка сравнения: " + ex.Message, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnCompareGreater_Click(object sender, RoutedEventArgs e)
    {
        if (_triangle1 == null || _triangle2 == null)
        {
            MessageBox.Show("Оба треугольника должны быть созданы.", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            bool result = _triangle1 > _triangle2;
            MessageBox.Show("Результат сравнения (площадь 1 > площадь 2): " + result, "Сравнение",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка сравнения: " + ex.Message, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnCopy_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (_triangle1 == null)
            {
                MessageBox.Show("Треугольник 1 не создан.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _triangle2 = new Triangle(_triangle1);
            UpdateInputFields();
            UpdateAllDisplays();
            MessageBox.Show("Треугольник 2 скопирован из треугольника 1 (конструктор копирования).", "Копирование",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка копирования: " + ex.Message, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}