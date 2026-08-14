using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Chemistry.Features.PeriodicTable.Interfaces;
using Chemistry.Features.PeriodicTable.Models;
using Chemistry.Services.PeriodicTable;

namespace Chemistry.Features.PeriodicTable.Main
{
    public partial class PeriodicTableViewModel : ObservableObject
    {
        private readonly IPeriodicTableProvider _provider;

        [ObservableProperty]
        private ObservableCollection<ElementModel> _elements = new();

        [ObservableProperty]
        private ObservableCollection<BohrShellModel> _bohrShells = new();

        [ObservableProperty]
        private ElementModel? _selectedElement;

        public PeriodicTableViewModel(IPeriodicTableProvider provider)
        {
            _provider = provider;
            LoadDataCommand.Execute(null); // Load data when the ViewModel is initialized
        }

        [RelayCommand]
        private async Task LoadDataAsync()
        {
            var data = await _provider.GetAllElementsAsync();

            Elements = new ObservableCollection<ElementModel>(data);
        }

        [RelayCommand]
        private void SelectElement(ElementModel element)
        {
            SelectedElement = element;

            GenerateBohrModel(element);
        }

        [RelayCommand]
        private void CloseElementDetails()
        {
            SelectedElement = null;
        }

        // ============================================================
        // LOGIC XỬ LÝ MÔ HÌNH BOHR CỦA NGUYÊN TỐ
        // ============================================================

        private void GenerateBohrModel(ElementModel element)
        {
            BohrShells.Clear();

            List<int> electronsPerShell = ParseElectronConfiguration(element.ElectronConfiguration);

            double baseDiameter = 40; // Đường kính lớp K (Lớp trong cùng)

            for (int i = 0; i < electronsPerShell.Count; i++)
            {
                int eCount = electronsPerShell[i];
                if (eCount == 0) continue;

                var shell = new BohrShellModel
                {
                    ShellLevel = i + 1,
                    Diameter = baseDiameter + (i * 35), // Các vòng ngoài rộng dần ra
                    SpinDuration = $"0:0:{4 + (i * 2)}" // Vòng ngoài quay chậm hơn (4s, 6s, 8s...)
                };

                // Tính góc cho từng hạt e- để chúng dàn đều trên quỹ đạo
                double angleStep = 360.0 / eCount;
                for (int j = 0; j < eCount; j++)
                {
                    shell.ElectronAngles.Add(j * angleStep);
                }

                BohrShells.Add(shell);
            }
        }

        private List<int> ParseElectronConfiguration(string? config)
        {
            int[] shells = new int[7];

            if (string.IsNullOrWhiteSpace(config))
                return shells.ToList();

            // 1. Dịch phần lõi Khí hiếm
            if (config.StartsWith("[He]")) { shells[0] = 2; }
            else if (config.StartsWith("[Ne]")) { shells[0] = 2; shells[1] = 8; }
            else if (config.StartsWith("[Ar]")) { shells[0] = 2; shells[1] = 8; shells[2] = 8; }
            else if (config.StartsWith("[Kr]")) { shells[0] = 2; shells[1] = 8; shells[2] = 18; shells[3] = 8; }
            else if (config.StartsWith("[Xe]")) { shells[0] = 2; shells[1] = 8; shells[2] = 18; shells[3] = 18; shells[4] = 8; }
            else if (config.StartsWith("[Rn]")) { shells[0] = 2; shells[1] = 8; shells[2] = 18; shells[3] = 32; shells[4] = 18; shells[5] = 8; }

            // 2. Dùng Regex dịch các phân lớp ở đuôi
            Regex regex = new Regex(@"(\d)[spdf](\d+)");
            MatchCollection matches = regex.Matches(config);

            foreach (Match match in matches)
            {
                if (match.Success)
                {
                    int shellLevel = int.Parse(match.Groups[1].Value);
                    int electrons = int.Parse(match.Groups[2].Value);

                    if (shellLevel >= 1 && shellLevel <= 7)
                    {
                        shells[shellLevel - 1] += electrons;
                    }
                }
            }

            return shells.ToList();
        }
    }
}
