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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PR11.Pages
{
    /// <summary>
    /// Логика взаимодействия для SavedBuildsPage.xaml
    /// </summary>
    public partial class SavedBuildsPage : Page
    {
        public SavedBuildsPage()
        {
            InitializeComponent();
            BuildsList.ItemsSource = Core.Context.assembly_.ToList();   
        }

        private void BuildsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var a = BuildsList.SelectedItem as assembly_;               
            int id = a.id;                                              

            var partIds = Core.Context.partassembly_.Where(x => x.assemblyid == id).Select(x => x.partid).ToList();  

            var parts = Core.Context.basepart_                          
                .Where(p => partIds.Contains(p.id)).ToList();

            PartsGrid.ItemsSource = parts;                              
            TotalPrice.Text = "Итого: " + parts.Sum(p => p.price).ToString("N0") + " ₽"; 

        }
    }
}
