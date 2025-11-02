using RegresionMinCuad.WPF.Services;
using System.Data;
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

namespace RegresionMinCuad.WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private DataTable _polyTable;
    private DataTable _rlmTable;
    private DataTable _simpleTable;

    public MainWindow()
    {
        InitializeComponent();
        BuildSimpleTable();
        BuildPolyTable();
        BuildRLMTable(2); 
    }

    private void BuildPolyTable()
    {
        _polyTable = new DataTable();
        _polyTable.Columns.Add("X", typeof(double));
        _polyTable.Columns.Add("Y", typeof(double));
        GridPoly.ItemsSource = _polyTable.DefaultView;
    }

    private void BtnAddRowPoly_Click(object sender, RoutedEventArgs e)
    {
        _polyTable.Rows.Add(0.0, 0.0);
    }

    private void BtnClearPoly_Click(object sender, RoutedEventArgs e)
    {
        _polyTable.Clear();
        TxtPolyResult.Text = "";
    }

    private void BtnLoadExamplePoly_Click(object sender, RoutedEventArgs e)
    {
        _polyTable.Clear();

        // Ejemplo 
        double[] xLinea = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };
        double[] yLinea = { 9.9, 9.0, 8.1, 7.1, 6.2, 5.3, 4.4, 3.6, 2.7, 1.8, 1.0, -0.7, -1.5, -2.3 };
        for (int i = 0; i < xLinea.Length; i++) _polyTable.Rows.Add(xLinea[i], yLinea[i]);

        
    }

    private void BtnCalcPoly_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            int degree = Math.Max(1, int.Parse(TxtDegree.Text));
            if (_polyTable.Rows.Count < degree + 1)
            {
                MessageBox.Show("Agrega al menos n+1 puntos.");
                return;
            }

            var a = LeastSquares.PolynomialRegression(_polyTable, degree);
            TxtPolyResult.Text = LeastSquares.FormatPolynomial(a);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
    }

    // ---- RLM ----
    private void BuildRLMTable(int nVars)
    {
        _rlmTable = new DataTable();
        for (int j = 1; j <= nVars; j++)
            _rlmTable.Columns.Add($"X{j}", typeof(double));
        _rlmTable.Columns.Add("Y", typeof(double));
        GridRLM.ItemsSource = _rlmTable.DefaultView;
    }

    private void BtnBuildRLM_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(TxtNVars.Text, out int n) || n < 1) { MessageBox.Show("n inválido"); return; }
        BuildRLMTable(n);
        TxtRLMResult.Text = "";
    }

    private void BtnAddRowRLM_Click(object sender, RoutedEventArgs e)
    {
        var row = _rlmTable.NewRow();
        for (int j = 0; j < _rlmTable.Columns.Count; j++) row[j] = 0.0;
        _rlmTable.Rows.Add(row);
    }

    private void BtnClearRLM_Click(object sender, RoutedEventArgs e)
    {
        _rlmTable.Clear();
        TxtRLMResult.Text = "";
    }

    private void BtnLoadExampleRLM_Click(object sender, RoutedEventArgs e)
    {
        // ejemplo de la tarea: n=2
        TxtNVars.Text = "2";
        BuildRLMTable(2);
        _rlmTable.Clear();

        double[] x1 = { 1, 1, 2, 2, 3, 3, 4, 4 };
        double[] x2 = { 1, 2, 1, 2, 1, 2, 1, 2 };
        double[] y = { 18, 12.8, 25.7, 20.6, 35.0, 29.8, 45.5, 40.3 };
        for (int i = 0; i < y.Length; i++)
        {
            var row = _rlmTable.NewRow();
            row["X1"] = x1[i];
            row["X2"] = x2[i];
            row["Y"] = y[i];
            _rlmTable.Rows.Add(row);
        }
    }

    private void BtnCalcRLM_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            int nVars = _rlmTable.Columns.Count - 1; // sin Y
            if (_rlmTable.Rows.Count < nVars + 1)
            {
                MessageBox.Show("Agrega al menos n+1 puntos.");
                return;
            }

            var a = LeastSquares.MultipleLinearRegression(_rlmTable, nVars);
            TxtRLMResult.Text = LeastSquares.FormatLinear(a, nVars);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
    }
    private void BuildSimpleTable()
    {
        _simpleTable = new DataTable();
        _simpleTable.Columns.Add("X", typeof(double));
        _simpleTable.Columns.Add("Y", typeof(double));
        if (GridSimple != null) GridSimple.ItemsSource = _simpleTable.DefaultView;
    }

    private void BtnAddRowSimple_Click(object sender, RoutedEventArgs e)
    {
        _simpleTable.Rows.Add(0.0, 0.0);
    }

    private void BtnClearSimple_Click(object sender, RoutedEventArgs e)
    {
        _simpleTable.Clear();
        TxtSimpleEq.Text = "";
        TxtSimpleR2.Text = "";
    }

    private void BtnLoadExampleSimple_Click(object sender, RoutedEventArgs e)
    {
        _simpleTable.Clear();
        double[] x = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };
        double[] y = { 9.9, 9.0, 8.1, 7.1, 6.2, 5.3, 4.4, 3.6, 2.7, 1.8, 1.0, -0.7, -1.5, -2.3 };
        for (int i = 0; i < x.Length; i++) _simpleTable.Rows.Add(x[i], y[i]);
    }

    private void BtnCalcSimple_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var (a0, a1, r2) = SimpleLinear.Fit(_simpleTable);
            TxtSimpleEq.Text = SimpleLinear.FormatLine(a0, a1);
            TxtSimpleR2.Text = $"R² = {r2:F6}";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
    }

}
