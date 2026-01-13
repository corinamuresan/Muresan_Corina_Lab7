using MuresanCorinaLab7.Models;
using SQLite;
using System.Collections.Generic;

namespace MuresanCorinaLab7.Models
{
    public class Shop
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        public string ShopName { get; set; }

        public string Adress { get; set; }

        public string ShopDetails
        {
            get { return ShopName + " " + Adress; }
        }
    }
}
