using BusinessLogic;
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
using DataAccess;
using Model;
using System.Reflection;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace ServiceEquipment
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IEntityBrowserService _browser;
        private readonly IServiceProvider _serviceProvider;

        private Type? _currentEntityType;
        private readonly Dictionary<string, TextBox> _filterTextBoxes = new(StringComparer.OrdinalIgnoreCase);

        public MainWindow(IEntityBrowserService browser, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _browser = browser;
            _serviceProvider = serviceProvider;

            EntitySelector.ItemsSource = new List<string>
            {
                "Alvallalkozok",
                "Belimo",
                "Berendezesek",
                "Csapadekviz",
                "Csovezetekek",
                "Kazanok",
                "Kontaktok",
                "Legcsatornak",
                "OsztoKgyujtok",
                "Projektek",
                "SplitKlimak",
                "Szaniter",
                "Szerelvenyek",
                "Szigeteles",
                "Szivattyuk",
                "Szolgaltatasok",
                "TagulasiTartly",
                "TarolokPufferek",
                "Vizlagyitok"
            };
        }

        private void EntitySelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EntitySelector.SelectedItem is not string selected)
                return;

            _currentEntityType = _browser.ResolveEntityType(selected);
            if (_currentEntityType == null)
            {
                MessageBox.Show($"Type for '{selected}' not found.");
                return;
            }

            GenerateGridColumnsAndFilters(_currentEntityType);
            LoadAllData();
        }

        private void LoadAllData()
        {
            if (_currentEntityType == null) return;

            var data = _browser.GetAll(_currentEntityType);
            EntityGrid.ItemsSource = data?.ToList();
        }

        private void GenerateGridColumnsAndFilters(Type entityType)
        {
            EntityGrid.Columns.Clear();
            ColumnFilterPanel.ItemsSource = null;
            _filterTextBoxes.Clear();

            // Build columns (all visible, ordered)
            var gridProps = _browser.GetOrderedGridProperties(entityType);
            foreach (var prop in gridProps)
            {
                var col = new DataGridTextColumn
                {
                    Header = prop.Name,
                    Binding = new Binding(prop.Name),
                    SortMemberPath = prop.Name
                };
                EntityGrid.Columns.Add(col);
            }

            // Build filter boxes only for filterable props
            var filterProps = _browser.GetFilterableProperties(entityType);
            var fields = new List<StackPanel>();

            foreach (var p in filterProps)
            {
                var tb = new TextBox
                {
                    Width = 120,
                    Margin = new Thickness(1),
                    Tag = p.Name,
                    ToolTip = $"Szűrés: {p.Name}",
                    Foreground = (Brush)Application.Current.FindResource("TextColor")
                };
                tb.TextChanged += FilterTextChanged;
                _filterTextBoxes[p.Name] = tb;

                var label = new Label
                {
                    Content = p.Name,
                    Foreground = tb.Foreground
                };

                fields.Add(new StackPanel
                {
                    Orientation = Orientation.Vertical,
                    Children = { label, tb }
                });
            }

            ColumnFilterPanel.ItemsSource = fields;
        }

        private void FilterTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_currentEntityType == null) return;

            // Extract current filter values (propName -> text)
            var filterValues = _filterTextBoxes.ToDictionary(
                kv => kv.Key,
                kv => kv.Value.Text ?? string.Empty,
                StringComparer.OrdinalIgnoreCase);

            var all = _browser.GetAll(_currentEntityType);
            var filtered = _browser.ApplyFilters(_currentEntityType, all, filterValues);
            EntityGrid.ItemsSource = filtered.ToList();
        }

        public void OpenSubcontractorWindow_Click(object sender, RoutedEventArgs e)
        {
            var subWindow = _serviceProvider.GetRequiredService<SubcontractorWindow>();
            subWindow.ShowDialog();
        }
    }
}
