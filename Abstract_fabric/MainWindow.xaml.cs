using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Abstract_fabric
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
   {
        private IFigureFactory _currentFactory;

        public MainWindow()
        {
            InitializeComponent();
            UpdateFactory();
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateFactory();
            ClearFigures();
        }

        private void UpdateFactory()
        {
            var selectedItem = ColorComboBox.SelectedItem as ComboBoxItem;
            if (selectedItem == null) return;

            switch (selectedItem.Content.ToString())
            {
                case "Красный":
                    _currentFactory = new RedFactory();
                    break;
                case "Синий":
                    _currentFactory = new BlueFactory();
                    break;
                case "Зеленый":
                    _currentFactory = new GreenFactory();
                    break;
                default:
                    _currentFactory = null;
                    break;
            }
        }

        private void ClearFigures()
        {
            FiguresPanel?.Children.Clear();
        }

        private void AddCircleButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentFactory != null)
            {
                var circle = _currentFactory.CreateCircle();
                FiguresPanel?.Children.Add(circle.CreateUIElement());
            }
            else
            {
                MessageBox.Show("Выберите цвет!");
            }
        }

        private void AddSquareButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentFactory != null)
            {
                var square = _currentFactory.CreateSquare();
                FiguresPanel?.Children.Add(square.CreateUIElement());
            }
            else
            {
                MessageBox.Show("Выберите цвет!");
            }
        }

        private void AddTriangleButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentFactory != null)
            {
                var triangle = _currentFactory.CreateTriangle();
                FiguresPanel?.Children.Add(triangle.CreateUIElement());
            }
            else
            {
                MessageBox.Show("Выберите цвет!");
            }
        }

        private void ClearAllButton_Click(object sender, RoutedEventArgs e)
        {
            ClearFigures();
        }
    }
}