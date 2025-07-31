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

namespace ServiceEquipment
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IDataServiceFactory _factory;
        private object _currentService;
        private Type _currentEntityType;
        private Dictionary<string, TextBox> _filterTextBoxes = new();
        private readonly string[] ColumnPriority = { "Id", "Megnevezes", "AnyagHuf", "DijHuf" };
        public MainWindow(IDataServiceFactory factory)
        {
            InitializeComponent();
            _factory = factory;

            // Populate ComboBox with available entities
            EntitySelector.ItemsSource = new List<string>
            {
                "Belimo",
                "Alvallalkozok",
                "Csovezetekek",
                "Csapadekviz"
            };            
        }

        private void EntitySelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EntitySelector.SelectedItem == null)
                return;

            string selected = EntitySelector.SelectedItem.ToString();
            _currentEntityType = ResolveEntityType(selected);
            if (_currentEntityType == null)
            {
                MessageBox.Show($"Type for '{selected}' not found.");
                return;
            }

            _currentService = _factory.GetServiceForType(_currentEntityType);
            if (_currentService == null)
            {
                MessageBox.Show($"No service found for type {_currentEntityType} from {_currentEntityType.Assembly}");
                return;
            }
            MessageBox.Show($"Resolved type: {_currentEntityType?.FullName}");
            GenerateGridColumnsAndFilters(_currentEntityType);

            LoadAllData();
        }

        private void LoadAllData()
        {
            if (_currentService == null) {
                MessageBox.Show("No data to return");
                return;
            }            

            var method = _currentService.GetType().GetMethod("GetAll");
            var result = method?.Invoke(_currentService, null) as IEnumerable<object>;
            EntityGrid.ItemsSource = result?.ToList();
            MessageBox.Show($"Loaded {result?.Count()} items.");
        }

        private void GenerateGridColumnsAndFilters(Type entityType)
        {
            EntityGrid.Columns.Clear();
            ColumnFilterPanel.ItemsSource = null;
            _filterTextBoxes = new();

            var props = entityType.GetProperties()
                .Where(p => p.PropertyType == typeof(string) || p.PropertyType.IsValueType)
                .ToList();

            // Rendezés: először a prioritás, majd ábécé
            var orderedProps = props
                .OrderBy(p =>
                {
                    int index = Array.IndexOf(ColumnPriority, p.Name);
                    return index >= 0 ? index : int.MaxValue;
                })
                .ThenBy(p => p.Name)
                .ToList();

            var filterFields = new List<StackPanel>();

            foreach (var prop in orderedProps)
            {
                // DataGrid oszlop
                var column = new DataGridTextColumn
                {
                    Header = prop.Name,
                    Binding = new Binding(prop.Name),
                    SortMemberPath = prop.Name
                };
                EntityGrid.Columns.Add(column);

                // Keresőmező
                var filterBox = new TextBox
                {
                    Width = 120,
                    Margin = new Thickness(1),
                    Tag = prop.Name,
                    ToolTip = $"Szűrés: {prop.Name}",
                    Foreground = (Brush)Application.Current.FindResource("TextColor"),                    
                };

                var label = new Label
                {
                    Content = prop.Name
                };
                label.Foreground = filterBox.Foreground;
                filterBox.TextChanged += FilterTextChanged;

                _filterTextBoxes[prop.Name] = filterBox;

                // Címkét nem adunk hozzá, csak TextBox-okat, hogy igazodjanak az oszlophoz
                filterFields.Add(new StackPanel
                {
                    Orientation = Orientation.Vertical,
                    Children = { label, filterBox },
                });
            }

            ColumnFilterPanel.ItemsSource = filterFields;
        }


        private void FilterTextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyPropertyBasedFilter();
        }

        private void ApplyPropertyBasedFilter()
        {
            if (_currentService == null)
            {
                return;
            }

            var method = _currentService.GetType().GetMethod("GetAll");
            var result = method?.Invoke(_currentService, null) as IEnumerable<object>;
            if (result == null)
                return;

            var filtered = result.Where(entity =>
            {
                foreach (var kvp in _filterTextBoxes)
                {
                    var prop = entity.GetType().GetProperty(kvp.Key);
                    var filterValue = kvp.Value.Text;

                    if (string.IsNullOrWhiteSpace(filterValue)) continue;

                    var propValue = prop?.GetValue(entity);
                    if (propValue == null) return false;

                    if (!propValue.ToString()!.ToLower().Contains(filterValue.ToLower()))
                        return false;
                }
                return true;
            });

            EntityGrid.ItemsSource = filtered.ToList();
        }
        //private void SearchBox_KeyUp(object sender, KeyEventArgs e)
        //{
        //    if (_currentService == null || _currentEntityType == null) return;

        //    string search = SearchBox.Text?.Trim().ToLower();
        //    if (string.IsNullOrEmpty(search))
        //    {
        //        LoadAllData();
        //        return;
        //    }

        //    var method = _currentService.GetType().GetMethod("SearchByName");
        //    var result = method?.Invoke(_currentService, new object[] { search }) as IEnumerable<object>;
        //    EntityGrid.ItemsSource = result?.ToList();
        //}

        private Type ResolveEntityType(string name)
        {
            // Match class name from the Models.Entities namespace
            return Assembly.GetAssembly(typeof(IEntity))
                           ?.GetTypes()
                           .FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
