using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartParking2._3
{
    public class Piano
    {
        public Cell cellSUD = new Cell("SUD");
        public Cell cellNORD = new Cell("NORD");
        public Cell nearestNotFullCell;
        public bool IsPianoOccupied { get; set; }
        public int PianoNumber { get; set; }

        public Piano(int pianoNumber)
        {
            IsPianoOccupied = false;
            PianoNumber = pianoNumber;
        }

        public void UpdatePianoStatus()
        {
            cellSUD.UpdateCellStatus();
            cellNORD.UpdateCellStatus();
            if (cellSUD.IsCellOccupied == true && cellNORD.IsCellOccupied == true)
            {
                IsPianoOccupied = true;
            }
            else
            {
                IsPianoOccupied = false;
            }
        }

        public void OccupiePiano()
        {
            UpdatePianoStatus();
            cellSUD.UpdateCellStatus();
            cellNORD.UpdateCellStatus();
            if (cellSUD.IsCellOccupied == false && cellNORD.IsCellOccupied == false)
            {
               
                cellSUD.OccupieCell();
                nearestNotFullCell = cellSUD;
            }
            else if (cellNORD.IsCellOccupied == false && cellSUD.IsCellOccupied == true)
            {
                cellNORD.OccupieCell();
                nearestNotFullCell = cellNORD;
            }
            else if (cellSUD.IsCellOccupied == false && cellNORD.IsCellOccupied == true)
            {
                cellSUD.OccupieCell();
                nearestNotFullCell = cellSUD;
            }
            else if (cellSUD.IsCellOccupied == true && cellNORD.IsCellOccupied == true)
            {
                Console.WriteLine("Piano is fully occupied.");
            }
            UpdatePianoStatus();
        }

        public void VacatePiano(string cellName, string boxName)
        {
            UpdatePianoStatus();
            if (cellName == "nord" && cellNORD.IsCellOccupied == true)
            {
                cellNORD.VacateCell(boxName);
            }
            else if (cellName == "sud" && cellSUD.IsCellOccupied == true)
            {
                cellSUD.VacateCell(boxName);
            }
            UpdatePianoStatus();
        }


    }
}
