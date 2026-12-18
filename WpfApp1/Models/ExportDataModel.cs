using ClassLibrary.Entities;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1.Models
{
    public static class ExportDataModel
    {
        public static void Export(MainWindow mainWindow, DataGrid dataGrid) 
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                FileName = "CartridgeExport.csv"
            };

            if (saveFileDialog.ShowDialog() != true)
            {
                return;
            }

            var list = dataGrid.ItemsSource as List<Cartriges>;

            try
            {
                using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName, false, new UTF8Encoding(true))) 
                {
                    writer.WriteLine("Модель;Серийный номер;Принтер;Дата покупки;Статус;Тип;Дата установки; Цена;Ресурс страниц;Тип печати");
                    
                    foreach (var row in list) 
                    {
                        writer.WriteLine(row.Model + ";" + row.SerialNumber + ";" + 
                            row.Printers?.PrinterName + ";" + row.DataPurchase?.ToString("dd.MM.yyyy") + ";" + row.Status);
                    }
                    MessageBox.Show("Данные успешно импортированны", "Успех", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Ошибка экспорта данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
