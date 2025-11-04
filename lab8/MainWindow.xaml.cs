using LibClass;
using LiveCharts;
using LiveCharts.Wpf;
using System.Reflection.Emit;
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

namespace lab8
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double xn = double.Parse(((TextBox)this.FindName("txtXn")).Text);
                double xk = double.Parse(((TextBox)this.FindName("txtXk")).Text);
                double h = double.Parse(((TextBox)this.FindName("txtH")).Text);

                Tabul tabul = new Tabul();
                tabul.GetList(xn, xk, h);

                dgResults.ItemsSource = tabul.points;



                var originalValues = new ChartValues<double>();
                var iterativeValues = new ChartValues<double>();
                var recursiveValues = new ChartValues<double>();
                var labels = new List<string>();

                foreach (var p in tabul.points)
                {
                    originalValues.Add(p.Y);
                    iterativeValues.Add(p.Y_cycle);
                    recursiveValues.Add(p.Y_rec);
                    labels.Add(p.X.ToString("F2"));
                }

                ResultChart.Series.Clear();

                ResultChart.Series.Add(new LineSeries
                {
                    Title = "|sin(x)|",
                    Values = originalValues,
                    PointGeometry = DefaultGeometries.Circle,
                    PointGeometrySize = 5
                });

                ResultChart.Series.Add(new LineSeries
                {
                    Title = "Iterative",
                    Values = iterativeValues,
                    PointGeometry = DefaultGeometries.Square,
                    PointGeometrySize = 5
                });

                ResultChart.Series.Add(new LineSeries
                {
                    Title = "Recursive",
                    Values = recursiveValues,
                    PointGeometry = DefaultGeometries.Diamond,
                    PointGeometrySize = 5
                });

                ResultChart.AxisX.Clear();
                ResultChart.AxisX.Add(new Axis
                {
                    Title = "x",
                    Labels = labels,
                    LabelsRotation = 45
                });

                ResultChart.AxisY.Clear();
                ResultChart.AxisY.Add(new Axis
                {
                    Title = "y"
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }
    }

}