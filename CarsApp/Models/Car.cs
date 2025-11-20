using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarsApp.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; } = "";
        public int Year { get; set; }

        public int BrandId { get; set; }
        public Brand? Brand { get; set; }

        public int ColorId { get; set; }
        public Color? Color { get; set; }
    }
}
