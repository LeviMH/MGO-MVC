using Microsoft.AspNetCore.Mvc;
using MGO_MVC.Models;
using MGO_MVC.Models.ViewModels;
using System.Linq;
using System.Collections.Generic;

namespace MGO_MVC.Controllers
{
    public class SalesController : Controller
    {
        private MGOContext context { get; set; }

        public SalesController(MGOContext ctx)
        {
            context = ctx;
        }

        //Sales by Category
        public IActionResult CategorySalesSummary()
        {
            var summary = (from saleItem in context.SaleItems
                           join item in context.Items
                               on saleItem.ItemId equals item.ItemId
                           join category in context.Categories
                               on item.CategoryId equals category.CategoryId
                           group saleItem by category.Name into g
                           select new CategorySalesSummaryViewModel
                           {
                               CategoryName = g.Key,
                               TotalSales = g.Sum(s => s.SaleQtySold * s.Item.Price)
                           })
                           .OrderBy(s => s.CategoryName)
                           .ToList();

            return View("CategorySalesSummary", summary);

        }
    }
}
