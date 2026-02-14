using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace MGO_MVC.Models.ViewModels
{
    public class CategorySalesSummaryViewModel
    {
        public string CategoryName { get; set; }
        public decimal TotalSales { get; set; }
    }
}

