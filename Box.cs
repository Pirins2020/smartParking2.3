using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartParking2._3
{
    public class Box
    {
        public bool IsOccupied { get; set; }
        public string Name { get; set; }
        public Box(string name)
        {
            IsOccupied = false;
            Name = name;
        }

        public void Occupy()
        {
            IsOccupied = true;
        }

        public void Vacate()
        {
            IsOccupied = false;
        }
    }
}
