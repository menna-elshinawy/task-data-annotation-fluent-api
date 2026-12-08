using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Sales_Database.modals
{
    internal class Sale
    {
        public int SaleId { get; set; }
        public DateOnly Date {  get; set; }
        public string Product {  get; set; }
        public string Customer { get; set; }
        public string Store {  get; set; }
        [ForeignKey(nameof(ProductId))]
        public int ProductId { get; set; }
        public Product product { get; set; }
        [ForeignKey(nameof(CustomerId))]
        public int CustomerId { get; set; }
        public Customer customer { get; set; }
        [ForeignKey (nameof(StoreId))]
        public int StoreId { get; set; }
        public Store store { get; set; }
    }
}
