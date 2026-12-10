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
using System.Data.Entity;

namespace PR11.Pages
{
    /// <summary>
    /// Логика взаимодействия для BuildPage.xaml
    /// </summary>
    public partial class BuildPage : Page
    {
        List<basepart_> build = new List<basepart_>();

        public BuildPage()
        {
            InitializeComponent();                                             

            var names = Core.Context.manufacturer_.Select(m => m.name).ToList();
            names.Insert(0, "Все производители");                              
            ManufacturerBox.ItemsSource = names;                               
            ManufacturerBox.SelectedIndex = 0;                                 
        }

       
        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            if (ManufacturerBox.SelectedItem == null) return;                  

            var parts = Core.Context.basepart_.ToList();                       

            parts = parts.Where(p => p.name.ToLower().Contains(SearchBox.Text.ToLower())).ToList(); 

            if (ManufacturerBox.SelectedIndex > 0)                             
                parts = parts.Where(p => p.Manufacturer == ManufacturerBox.SelectedItem.ToString()).ToList();

            PartsGrid.ItemsSource = parts;                                     
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var part = (sender as Button).DataContext as basepart_;            

            var old = build.FirstOrDefault(p => p.parttypeid == part.parttypeid); 
            if (old != null) build.Remove(old);                                
            build.Add(part);                                                   

            string error = Check();                                           
            if (error != null)                                                
            {
                MessageBox.Show(error, "Несовместимо");                       
                build.Remove(part);                                           
                if (old != null) build.Add(old);                              
            }

            BuildGrid.ItemsSource = null;                                      
            BuildGrid.ItemsSource = build;

            decimal sum = 0;                                                   
            foreach (var p in build) sum += p.price;
            TotalPrice.Text = "Итого: " + sum.ToString("N0") + " ₽";
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            var part = (sender as Button).DataContext as basepart_;
            build.Remove(part);
            BuildGrid.ItemsSource = null;                                      
            BuildGrid.ItemsSource = build;
            decimal sum = 0;                                                   
            foreach (var p in build) sum += p.price;
            TotalPrice.Text = "Итого: " + sum.ToString("N0") + " ₽";
        }

            int Id(int type)
        {
            var p = build.FirstOrDefault(x => x.parttypeid == type);
            return p == null ? 0 : p.id;
        }

        string Check()
        {
            var db = Core.Context;
            var cpu = db.cpu_.Find(Id(1));                 
            var gpu = db.gpu_.Find(Id(2));                 
            var ram = db.ram_.Find(Id(3));                 
            var mb = db.motherboard_.Find(Id(4));         
            var psu = db.powersupply_.Find(Id(6));        
            int caseId = Id(5);                           
            int coolerId = Id(7);                         

            // 1. Сокет процессора = сокет платы
            if (cpu != null && mb != null && cpu.socketid != mb.socketid)
                return "Сокет процессора не подходит к материнской плате";

            // 1. Кулер поддерживает сокет процессора (смотрим таблицу socketprocessorcooler$)
            if (cpu != null && coolerId > 0 &&
                !db.socketprocessorcooler_.Any(x => x.processorcoolerid == coolerId && x.socketid == cpu.socketid))
                return "Кулер не подходит к сокету процессора";

            // 2. Корпус поддерживает форм-фактор платы (таблица boardformfactorcase$)
            if (mb != null && caseId > 0 &&
                !db.boardformfactorcase_.Any(x => x.caseid == caseId && x.formfactorid == mb.formfactorid))
                return "Материнская плата не помещается в корпус";

            // 3. Тип памяти платы = тип ОЗУ
            if (mb != null && ram != null && mb.memorytypeid != ram.memorytypeid)
                return "Тип памяти не подходит к материнской плате";

            // 4. Мощность БП не меньше той, что нужна видеокарте
            if (gpu != null && psu != null && psu.power < gpu.recommendpower)
                return "Блок питания слишком слабый для видеокарты";

            return null;                                   
        }

       
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (build.Count == 0 || NameBox.Text == "" || AuthorBox.Text == "") 
            {
                MessageBox.Show("Добавьте комплектующие, название и автора");
                return;
            }

            var a = new assembly_();                       
            a.name = NameBox.Text;
            a.author = AuthorBox.Text;
            Core.Context.assembly_.Add(a);                 
            Core.Context.SaveChanges();                    

            foreach (var p in build)                       
            {
                var pa = new partassembly_();
                pa.partid = p.id;                          
                pa.assemblyid = a.id;                      
                Core.Context.partassembly_.Add(pa);
            }
            Core.Context.SaveChanges();                    

            MessageBox.Show("Сборка сохранена!");

            build.Clear();
            BuildGrid.ItemsSource = null;                  
            BuildGrid.ItemsSource = build;
            NameBox.Text = "";
            AuthorBox.Text = "";
        }
    }
}
