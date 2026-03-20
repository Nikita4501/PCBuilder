using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PCBuilder
{
    public partial class PartsSelectionPage : Page
    {
        private ObservableCollection<basepart_> selectedParts = new ObservableCollection<basepart_>();
        private List<parttype_> partTypes;
        private List<manufacturer_> manufacturers;

        public PartsSelectionPage()
        {
            InitializeComponent();
            lvSelectedParts.ItemsSource = selectedParts;
            LoadPartTypesAndManufacturers();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateTotalPrice();
        }

        private void LoadPartTypesAndManufacturers()
        {
            partTypes = Core.Context.parttype_.ToList();
            cbPartType.ItemsSource = partTypes;
            cbPartType.SelectedIndex = 0;

            manufacturers = Core.Context.manufacturer_.ToList();
            manufacturers.Insert(0, new manufacturer_ { id = 0, name = "Все" });
            cbManufacturer.ItemsSource = manufacturers;
            cbManufacturer.SelectedIndex = 0;
        }

        private void LoadParts()
        {
            if (cbPartType.SelectedItem == null) return;

            int typeId = (int)cbPartType.SelectedValue;
            var query = Core.Context.basepart_
                .Include("cpu_")
                .Include("gpu_")
                .Include("ram_")
                .Include("motherboard_")
                .Include("case_")
                .Include("powersupply_")
                .Include("processorcooler_")
                .Include("storagedevice_")
                .Where(p => p.parttypeid == typeId);

            if (!string.IsNullOrWhiteSpace(tbSearch.Text))
                query = query.Where(p => p.name.Contains(tbSearch.Text));

            if (cbManufacturer.SelectedValue != null && (int)cbManufacturer.SelectedValue != 0)
            {
                int manId = (int)cbManufacturer.SelectedValue;
                query = query.Where(p => p.manufacturerid == manId);
            }

            lvParts.ItemsSource = query.ToList();
        }

        private void cbPartType_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadParts();
        private void tbSearch_TextChanged(object sender, TextChangedEventArgs e) => LoadParts();
        private void cbManufacturer_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadParts();

        private async void btnAddPart_Click(object sender, RoutedEventArgs e)
        {
            int partId = (int)((Button)sender).Tag;

            var newPart = Core.Context.basepart_
                .Include("cpu_")
                .Include("gpu_")
                .Include("ram_")
                .Include("motherboard_")
                .Include("case_")
                .Include("powersupply_")
                .Include("processorcooler_")
                .Include("storagedevice_")
                .FirstOrDefault(p => p.id == partId);

            if (newPart == null) return;

            if (!IsCompatible(newPart, selectedParts, out string error))
            {
                MessageBox.Show(error, "Несовместимость", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string newType = newPart.parttype_.name;
            if (newType != "StorageDevice")
            {
                var existing = selectedParts.FirstOrDefault(p => p.parttype_.name == newType);
                if (existing != null)
                {
                    var result = MessageBox.Show($"Деталь типа {newType} уже выбрана. Заменить её?", "Подтверждение",
                                                 MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (result == MessageBoxResult.Yes)
                        selectedParts.Remove(existing);
                    else
                        return;
                }
            }

            selectedParts.Add(newPart);
            UpdateTotalPrice();
        }

        private void btnRemovePart_Click(object sender, RoutedEventArgs e)
        {
            int partId = (int)((Button)sender).Tag;
            var part = selectedParts.FirstOrDefault(p => p.id == partId);
            if (part != null)
            {
                selectedParts.Remove(part);
                UpdateTotalPrice();
            }
        }

        private void UpdateTotalPrice()
        {
            decimal total = selectedParts.Sum(p => p.price);
            tbTotalPrice.Text = total.ToString("C");
        }

        private bool IsCompatible(basepart_ newPart, IEnumerable<basepart_> selected, out string error)
        {
            error = "";

            int? cpuId = selected.FirstOrDefault(p => p.parttype_.name == "CPU")?.id;
            int? gpuId = selected.FirstOrDefault(p => p.parttype_.name == "GPU")?.id;
            int? mbId = selected.FirstOrDefault(p => p.parttype_.name == "Motherboard")?.id;
            int? ramId = selected.FirstOrDefault(p => p.parttype_.name == "RAM")?.id;
            int? caseId = selected.FirstOrDefault(p => p.parttype_.name == "Case")?.id;
            int? psuId = selected.FirstOrDefault(p => p.parttype_.name == "PowerSupply")?.id;
            int? coolerId = selected.FirstOrDefault(p => p.parttype_.name == "ProcessorCooler")?.id;

            string newType = newPart.parttype_.name;

            switch (newType)
            {
                case "CPU":
                    var newCpu = Core.Context.cpu_.Find(newPart.id);
                    if (newCpu != null)
                    {
                        if (mbId.HasValue)
                        {
                            var mb = Core.Context.motherboard_.Find(mbId.Value);
                            if (mb != null && mb.socketid != newCpu.socketid)
                            {
                                error = "Сокет процессора не совместим с материнской платой.";
                                return false;
                            }
                        }
                        if (coolerId.HasValue)
                        {
                            if (!Core.Context.socketprocessorcooler_.Any(spc => spc.processorcoolerid == coolerId.Value && spc.socketid == newCpu.socketid))
                            {
                                error = "Кулер не поддерживает сокет процессора.";
                                return false;
                            }
                        }
                    }
                    break;

                case "Motherboard":
                    var newMb = Core.Context.motherboard_.Find(newPart.id);
                    if (newMb != null)
                    {
                        if (cpuId.HasValue)
                        {
                            var cpu = Core.Context.cpu_.Find(cpuId.Value);
                            if (cpu != null && cpu.socketid != newMb.socketid)
                            {
                                error = "Сокет материнской платы не совместим с процессором.";
                                return false;
                            }
                        }
                        if (coolerId.HasValue)
                        {
                            if (!Core.Context.socketprocessorcooler_.Any(spc => spc.processorcoolerid == coolerId.Value && spc.socketid == newMb.socketid))
                            {
                                error = "Кулер не поддерживает сокет материнской платы.";
                                return false;
                            }
                        }
                        if (caseId.HasValue)
                        {
                            if (!Core.Context.boardformfactorcase_.Any(bfc => bfc.caseid == caseId.Value && bfc.formfactorid == newMb.formfactorid))
                            {
                                error = "Корпус не поддерживает форм-фактор материнской платы.";
                                return false;
                            }
                        }
                        if (ramId.HasValue)
                        {
                            var ram = Core.Context.ram_.Find(ramId.Value);
                            if (ram != null && ram.memorytypeid != newMb.memorytypeid)
                            {
                                error = "Тип памяти материнской платы не совместим с оперативной памятью.";
                                return false;
                            }
                        }
                    }
                    break;

                case "ProcessorCooler":
                    var newCooler = Core.Context.processorcooler_.Find(newPart.id);
                    if (newCooler != null)
                    {
                        if (cpuId.HasValue)
                        {
                            var cpu = Core.Context.cpu_.Find(cpuId.Value);
                            if (cpu != null && !Core.Context.socketprocessorcooler_.Any(spc => spc.processorcoolerid == newCooler.id && spc.socketid == cpu.socketid))
                            {
                                error = "Кулер не поддерживает сокет процессора.";
                                return false;
                            }
                        }
                        if (mbId.HasValue)
                        {
                            var mb = Core.Context.motherboard_.Find(mbId.Value);
                            if (mb != null && !Core.Context.socketprocessorcooler_.Any(spc => spc.processorcoolerid == newCooler.id && spc.socketid == mb.socketid))
                            {
                                error = "Кулер не поддерживает сокет материнской платы.";
                                return false;
                            }
                        }
                    }
                    break;

                case "Case":
                    var newCase = Core.Context.case_.Find(newPart.id);
                    if (newCase != null)
                    {
                        if (mbId.HasValue)
                        {
                            var mb = Core.Context.motherboard_.Find(mbId.Value);
                            if (mb != null && !Core.Context.boardformfactorcase_.Any(bfc => bfc.caseid == newCase.id && bfc.formfactorid == mb.formfactorid))
                            {
                                error = "Корпус не поддерживает форм-фактор материнской платы.";
                                return false;
                            }
                        }
                    }
                    break;

                case "RAM":
                    var newRam = Core.Context.ram_.Find(newPart.id);
                    if (newRam != null)
                    {
                        if (mbId.HasValue)
                        {
                            var mb = Core.Context.motherboard_.Find(mbId.Value);
                            if (mb != null && mb.memorytypeid != newRam.memorytypeid)
                            {
                                error = "Тип памяти не совместим с материнской платой.";
                                return false;
                            }
                        }
                    }
                    break;

                case "GPU":
                    var newGpu = Core.Context.gpu_.Find(newPart.id);
                    if (newGpu != null)
                    {
                        if (psuId.HasValue)
                        {
                            var psu = Core.Context.powersupply_.Find(psuId.Value);
                            if (psu != null && newGpu.recommendpower.HasValue && psu.power < newGpu.recommendpower.Value)
                            {
                                error = "Мощность блока питания недостаточна для видеокарты.";
                                return false;
                            }
                        }
                    }
                    break;

                case "PowerSupply":
                    var newPsu = Core.Context.powersupply_.Find(newPart.id);
                    if (newPsu != null)
                    {
                        if (gpuId.HasValue)
                        {
                            var gpu = Core.Context.gpu_.Find(gpuId.Value);
                            if (gpu != null && gpu.recommendpower.HasValue && newPsu.power < gpu.recommendpower.Value)
                            {
                                error = "Мощность блока питания недостаточна для видеокарты.";
                                return false;
                            }
                        }
                    }
                    break;

                case "StorageDevice":
                    break;
            }

            return true;
        }

        private async void btnSaveAssembly_Click(object sender, RoutedEventArgs e)
        {
            if (!selectedParts.Any())
            {
                MessageBox.Show("Сборка пуста.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new InputDialog("Введите название сборки и имя автора:", "Название", "Автор");
            if (dialog.ShowDialog() == true)
            {
                var assembly = new assembly_
                {
                    name = dialog.Answer1,
                    author = dialog.Answer2
                };
                Core.Context.assembly_.Add(assembly);
                await Core.Context.SaveChangesAsync();

                foreach (var part in selectedParts)
                {
                    Core.Context.partassembly_.Add(new partassembly_
                    {
                        assemblyid = assembly.id,
                        partid = part.id
                    });
                }
                await Core.Context.SaveChangesAsync();

                MessageBox.Show("Сборка сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }

    public class InputDialog : Window
    {
        public string Answer1 { get; private set; }
        public string Answer2 { get; private set; }

        public InputDialog(string prompt, string label1, string label2)
        {
            Title = "Ввод данных";
            Width = 300;
            Height = 200;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;

            var stack = new StackPanel { Margin = new Thickness(10) };
            stack.Children.Add(new TextBlock { Text = prompt, Margin = new Thickness(0, 0, 0, 10), TextWrapping = TextWrapping.Wrap });

            stack.Children.Add(new TextBlock { Text = label1 });
            var txt1 = new TextBox { Margin = new Thickness(0, 0, 0, 10) };
            stack.Children.Add(txt1);

            stack.Children.Add(new TextBlock { Text = label2 });
            var txt2 = new TextBox { Margin = new Thickness(0, 0, 0, 10) };
            stack.Children.Add(txt2);

            var btnOk = new Button { Content = "OK", Width = 60, HorizontalAlignment = HorizontalAlignment.Right };
            btnOk.Click += (s, e) => { Answer1 = txt1.Text; Answer2 = txt2.Text; DialogResult = true; };
            stack.Children.Add(btnOk);

            Content = stack;
        }
    }
}