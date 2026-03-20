using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PCBuilder
{
    public partial class SavedAssembliesPage : Page
    {
        public SavedAssembliesPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAssemblies();
        }

        private void LoadAssemblies()
        {
            lvAssemblies.ItemsSource = Core.Context.assembly_.ToList();
        }

        private void lvAssemblies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvAssemblies.SelectedItem is assembly_ selected)
            {
                var parts = Core.Context.partassembly_
                            .Where(pa => pa.assemblyid == selected.id)
                            .Select(pa => pa.basepart_)
                            .Include("cpu_")
                            .Include("gpu_")
                            .Include("ram_")
                            .Include("motherboard_")
                            .Include("case_")
                            .Include("powersupply_")
                            .Include("processorcooler_")
                            .Include("storagedevice_")
                            .ToList();

                lvAssemblyParts.ItemsSource = parts;
                tbTotalPrice.Text = parts.Sum(p => p.price).ToString("C");
            }
        }
    }
}