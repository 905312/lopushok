using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Lopushokk.Models;
using Microsoft.EntityFrameworkCore;

namespace Lopushokk.ViewModels
{
    public class ProductListViewModel : ViewModelBase
    {
        private string _searchText = "";
        private string _selectedSort = "По умолчанию";
        private ProductType? _selectedType;
        private Product? _selectedProduct;
        private int _currentPage = 1;
        private int _totalItems;
        private const int PageSize = 20;

        public string SearchText { get => _searchText; set { if (SetProperty(ref _searchText, value)) Refresh(); } }
        public string SelectedSort { get => _selectedSort; set { if (SetProperty(ref _selectedSort, value)) Refresh(); } }
        public ProductType? SelectedType { get => _selectedType; set { if (SetProperty(ref _selectedType, value)) Refresh(); } }
        public int CurrentPage { get => _currentPage; set { if (SetProperty(ref _currentPage, value)) Refresh(); } }
        public Product? SelectedProduct 
        { 
            get => _selectedProduct; 
            set 
            { 
                if (SetProperty(ref _selectedProduct, value) && value != null) 
                    OpenEdit(value); 
            } 
        }

        public ObservableCollection<Product> Products { get; } = new();
        public ObservableCollection<Product> SelectedProducts { get; } = new();
        public ObservableCollection<ProductType> ProductTypes { get; } = new();
        public List<string> SortOptions { get; } = new() { "По умолчанию", "Наименование (возр)", "Наименование (убыв)", "Цех (возр)", "Цех (убыв)", "Стоимость (возр)", "Стоимость (убыв)" };

        public ProductListViewModel()
        {
            LoadProductTypes();
            Refresh();
        }

        private async void LoadProductTypes()
        {
            using var db = new MydbContext();
            var types = await db.ProductTypes.ToListAsync();
            ProductTypes.Clear();
            ProductTypes.Add(new ProductType { Id = 0, Title = "Все типы" });
            foreach (var t in types) ProductTypes.Add(t);
            SelectedType = ProductTypes[0];
        }

        public async void Refresh()
        {
            using var db = new MydbContext();
            var query = db.Products
                .Include(p => p.ProductType)
                .Include(p => p.ProductMaterials).ThenInclude(pm => pm.Material)
                .Include(p => p.ProductSales)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchText))
                query = query.Where(p => p.Title.ToLower().Contains(SearchText.ToLower()) || p.Description.ToLower().Contains(SearchText.ToLower()));

            if (SelectedType != null && SelectedType.Id != 0)
                query = query.Where(p => p.ProductTypeId == SelectedType.Id);

            switch (SelectedSort)
            {
                case "Наименование (возр)": query = query.OrderBy(p => p.Title); break;
                case "Наименование (убыв)": query = query.OrderByDescending(p => p.Title); break;
                case "Цех (возр)": query = query.OrderBy(p => p.ProductionWorkshopNumber); break;
                case "Цех (убыв)": query = query.OrderByDescending(p => p.ProductionWorkshopNumber); break;
                case "Стоимость (возр)": query = query.OrderBy(p => p.MinCostForAgent); break;
                case "Стоимость (убыв)": query = query.OrderByDescending(p => p.MinCostForAgent); break;
            }

            _totalItems = await query.CountAsync();
            var items = await query.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToListAsync();

            Products.Clear();
            foreach (var item in items) Products.Add(item);
        }

        public async void OpenEdit(Product? product = null)
        {
            var vm = new EditProductViewModel(product);
            // I'll need a way to open the window from here. Usually via a service or messenger.
            // For simplicity in this task, I'll use a delegate or event.
            OnRequestEdit?.Invoke(vm);
        }

        public event Action<EditProductViewModel>? OnRequestEdit;

        public async void ChangeCost(decimal value)
        {
            using var db = new MydbContext();
            foreach (var p in SelectedProducts)
            {
                var dbProd = await db.Products.FindAsync(p.Id);
                if (dbProd != null)
                {
                    dbProd.MinCostForAgent += value;
                    db.Products.Update(dbProd);
                }
            }
            await db.SaveChangesAsync();
            Refresh();
        }

        public int TotalPages => (int)Math.Ceiling((double)_totalItems / PageSize);

        public void NextPage() { if (CurrentPage < TotalPages) CurrentPage++; }
        public void PrevPage() { if (CurrentPage > 1) CurrentPage--; }
    }
}
