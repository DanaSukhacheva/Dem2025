using Dem2025.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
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

namespace DemoExamSolution.AdditionalWindows
{
    /// <summary>
    /// Логика взаимодействия для ProductForm.xaml
    /// </summary>
    public partial class ProductForm : Window
    {
        private readonly DemoExamEntities _context;
        private Products _currentProduct;
        private bool _isEditMode;

        public ProductForm()
        {
            InitializeComponent();
            _context = DemoExamEntities.GetContext();
           
        }

        public ProductForm(Products product) : this()
        {
            _currentProduct = product;
            _isEditMode = true;
           
        }

       

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
           
        }

      

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
           
        }

        private void PhotoBtn_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}
