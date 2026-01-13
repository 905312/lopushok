using System;
using System.Collections.Generic;
using System.Linq;

namespace Lopushokk.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public int? ProductTypeId { get; set; }

    public string ArticleNumber { get; set; } = null!;

    public string? Description { get; set; }

    public string? Image { get; set; }

    public int? ProductionPersonCount { get; set; }

    public int? ProductionWorkshopNumber { get; set; }

    public decimal MinCostForAgent { get; set; }

    public virtual ICollection<ProductCostHistory> ProductCostHistories { get; set; } = new List<ProductCostHistory>();

    public virtual ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();

    public virtual ICollection<ProductSale> ProductSales { get; set; } = new List<ProductSale>();

    public virtual ProductType? ProductType { get; set; }

    public decimal CalculatedCost => ProductMaterials.Sum(pm => (decimal)(pm.Count ?? 0) * pm.Material.Cost);
    public bool HasSalesLastMonth => ProductSales.Any(ps => ps.SaleDate >= DateOnly.FromDateTime(DateTime.Now.AddMonths(-1)));
}
