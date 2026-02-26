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

namespace wpf_fabric
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private CircleCreator _currentCircleCreator;
        private SquareCreator _currentSquareCreator;
        private TriangleCreator _currentTriangleCreator;

        public MainWindow()
        {
            InitializeComponent();
            UpdateCreators();
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateCreators();
        }

        private void UpdateCreators()
        {
            var selectedItem = ColorComboBox.SelectedItem as ComboBoxItem;
            if (selectedItem == null) return;

            switch (selectedItem.Content.ToString())
            {
                case "Красный":
                    _currentCircleCreator = new RedCircleCreator();
                    _currentSquareCreator = new RedSquareCreator();
                    _currentTriangleCreator = new RedTriangleCreator();
                    break;
                case "Синий":
                    _currentCircleCreator = new BlueCircleCreator();
                    _currentSquareCreator = new BlueSquareCreator();
                    _currentTriangleCreator = new BlueTriangleCreator();
                    break;
                case "Зеленый":
                    _currentCircleCreator = new GreenCircleCreator();
                    _currentSquareCreator = new GreenSquareCreator();
                    _currentTriangleCreator = new GreenTriangleCreator();
                    break;
            }
        }

        private void AddCircleButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCircleCreator != null)
            {
                var circle = _currentCircleCreator.CreateCircle();
                FiguresPanel.Children.Add(circle.CreateUIElement());
            }
        }

        private void AddSquareButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentSquareCreator != null)
            {
                var square = _currentSquareCreator.CreateSquare();
                FiguresPanel.Children.Add(square.CreateUIElement());
            }
        }

        private void AddTriangleButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTriangleCreator != null)
            {
                var triangle = _currentTriangleCreator.CreateTriangle();
                FiguresPanel.Children.Add(triangle.CreateUIElement());
            }
        }
    }
}