using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Lopushokk.Models;
using Microsoft.EntityFrameworkCore;

namespace Lopushokk.ViewModels
{
    public class EditProductViewModel : ViewModelBase
    {
        private Product _product;
        private ProductType? _selectedType;
        private string _materialSearch = "";

        public Product Product { get => _product; set => SetProperty(ref _product, value); }
        public ProductType? SelectedType { get => _selectedType; set => SetProperty(ref _selectedType, value); }
        public string MaterialSearch { get => _materialSearch; set { if (SetProperty(ref _materialSearch, value)) SearchMaterials(); } }

        public ObservableCollection<ProductType> ProductTypes { get; } = new();
        public ObservableCollection<Material> AvailableMaterials { get; } = new();
        public ObservableCollection<ProductMaterial> SelectedMaterials { get; } = new();

        public event Action? RequestClose;

        public EditProductViewModel(Product? product = null)
        {
            if (product == null)
            {
                _product = new Product { ArticleNumber = "", Title = "", MinCostForAgent = 0 };
            }
            else
            {
                _product = product;
                foreach (var pm in product.ProductMaterials) SelectedMaterials.Add(pm);
            }

            LoadData();
        }

        private async void LoadData()
        {
            using var db = new MydbContext();
            var types = await db.ProductTypes.ToListAsync();
            foreach (var t in types) ProductTypes.Add(t);
            SelectedType = ProductTypes.FirstOrDefault(t => t.Id == Product.ProductTypeId);
            SearchMaterials();
        }

        private async void SearchMaterials()
        {
            using var db = new MydbContext();
            var query = db.Materials.AsQueryable();
            if (!string.IsNullOrWhiteSpace(MaterialSearch))
                query = query.Where(m => m.Title.ToLower().Contains(MaterialSearch.ToLower()));
            
            var materials = await query.Take(10).ToListAsync();
            AvailableMaterials.Clear();
            foreach (var m in materials) AvailableMaterials.Add(m);
        }

        public void AddMaterial(Material m)
        {
            if (SelectedMaterials.Any(sm => sm.MaterialId == m.Id)) return;
            SelectedMaterials.Add(new ProductMaterial { MaterialId = m.Id, Material = m, Product = Product, ProductId = Product.Id, Count = 1 });
        }

        public void RemoveMaterial(ProductMaterial pm) => SelectedMaterials.Remove(pm);

        public async Task<bool> Save()
        {
            if (string.IsNullOrWhiteSpace(Product.Title) || string.IsNullOrWhiteSpace(Product.ArticleNumber)) return false;
            
            using var db = new MydbContext();
            
            // Validate unique article
            if (Product.Id == 0 && await db.Products.AnyAsync(p => p.ArticleNumber == Product.ArticleNumber)) return false;

            Product.ProductTypeId = SelectedType?.Id;

            if (Product.Id == 0) db.Products.Add(Product);
            else db.Products.Update(Product);

            // Handle materials
            var existingPm = await db.ProductMaterials.Where(pm => pm.ProductId == Product.Id).ToListAsync();
            db.ProductMaterials.RemoveRange(existingPm);
            foreach (var pm in SelectedMaterials)
            {
                pm.ProductId = Product.Id;
                db.ProductMaterials.Add(new ProductMaterial { ProductId = Product.Id, MaterialId = pm.MaterialId, Count = pm.Count });
            }

            await db.SaveChangesAsync();
            return true;
        }

        public async Task Delete()
        {
            if (Product.Id == 0) return;
            using var db = new MydbContext();
            var hasSales = await db.ProductSales.AnyAsync(ps => ps.ProductId == Product.Id);
            if (hasSales) return;

            var materials = await db.ProductMaterials.Where(pm => pm.ProductId == Product.Id).ToListAsync();
            db.ProductMaterials.RemoveRange(materials);
            var history = await db.ProductCostHistories.Where(ph => ph.ProductId == Product.Id).ToListAsync();
            db.ProductCostHistories.RemoveRange(history);
            
            db.Products.Remove(Product);
            await db.SaveChangesAsync();
        }
    }
}
