using DataAccess;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;
using BusinessLogic;

namespace ServiceEquipment
{
    /// <summary>
    /// Interaction logic for SubcontractorWindow.xaml
    /// </summary>
    public partial class SubcontractorWindow : Window
    {
        private readonly ISubcontractorServiceInterface _subService;
        public SubcontractorWindow(ISubcontractorServiceInterface subService)
        {
            InitializeComponent();
            _subService = subService;

            LoadData();
        }

        private void LoadData()
        {
            
            AlvallalkozokGrid.ItemsSource = _subService.GetAll();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            AlvallalkozokGrid.ItemsSource = _subService.SearchByName(SearchBox.Text);
        }
    }
}
