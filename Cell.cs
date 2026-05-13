using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartParking2._3
{
    public class Cell
    {
        public Box boxEST = new Box("EST");
        public Box boxOVEST = new Box("OVEST");
        public Box nearestNotFullBox;
        public string CellName { get; set; }
        public bool IsCellOccupied { get; set; }

        public Cell(string name)
        {
            IsCellOccupied = false;
            CellName = name;
        }

        public void UpdateCellStatus()
        {
            if (boxEST.IsOccupied == true && boxOVEST.IsOccupied == true)
            {
                IsCellOccupied = true;
            }
            else
            { 
                IsCellOccupied = false;
            }

        }

        public void OccupieCell()
        { 
            UpdateCellStatus();
            if (boxEST.IsOccupied == false && boxOVEST.IsOccupied == false)
            {
                boxEST.Occupy();
                nearestNotFullBox = boxEST;
            }
            else if (boxEST.IsOccupied == false && boxOVEST.IsOccupied == true)
            {
                boxEST.Occupy();
                nearestNotFullBox = boxEST;
            }
            else if (boxOVEST.IsOccupied == false && boxEST.IsOccupied == true)
            {
                boxOVEST.Occupy();
                nearestNotFullBox = boxOVEST;
            }
            else if (boxOVEST.IsOccupied == true && boxEST.IsOccupied == true)
            {
                Console.WriteLine("Cell is fully occupied.");
            }
                UpdateCellStatus();
        }

        public void VacateCell(string boxName)
        {
            UpdateCellStatus();
            if (boxName == "est" && boxEST.IsOccupied == true)
            { 
                boxEST.Vacate();
            }
            else if (boxName == "ovest" && boxOVEST.IsOccupied == true)
            {
                boxOVEST.Vacate();
            }
            else
            {
                Console.WriteLine("Invalid box name or box is already vacant.");
            }
            UpdateCellStatus();
        }
    }
}
