using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartParking2._3
{
    public class Column
    {
        public Piano[] piani = new Piano[23];
        public bool IsColumnOccupied { get; set; }
        public Piano nearestPianoDown;
        public Piano nearestPianoUp;
        private int indexDown;
        private int indexUp;

        public int ColumnNumber { get; set; }

        public Column(int columnNumber)
        {
            for (int i = 0; i < piani.Length; i++)
            {
                piani[i] = new Piano(i + 1);
            }

            IsColumnOccupied = false;
            ColumnNumber = columnNumber;
        }

        public void UpdateColumnStatus()
        {
            foreach (Piano piano in piani)
            {
                piano.UpdatePianoStatus();
            }
            if (piani.All(p => p.IsPianoOccupied))
            {
                IsColumnOccupied = true;
            }
            else
            {
                IsColumnOccupied = false;
            }
        }

        public void OccupieColumn()
        {
            UpdateColumnStatus();
            for (int i = 11; i > -1; i--)
            {
                if (piani[i].IsPianoOccupied == false)
                {
                    nearestPianoDown = piani[i];
                    break;
                }
            }
            for (int i = 12; i < piani.Length; i++)
            {
                if (piani[i].IsPianoOccupied == false)
                {
                    nearestPianoUp = piani[i];
                    break;
                }
            }
            if (nearestPianoDown != null && nearestPianoUp != null)
            {
                indexDown = 12 - nearestPianoDown.PianoNumber;
                indexUp = nearestPianoUp.PianoNumber - 12;
                if (indexDown <= indexUp)
                {
                    nearestPianoDown.OccupiePiano();
                    Console.WriteLine($" Piano:{nearestPianoDown.PianoNumber}, Cell:{nearestPianoDown.nearestNotFullCell.CellName}, Box:{nearestPianoDown.nearestNotFullCell.nearestNotFullBox.Name}");
                }
                else
                {
                    nearestPianoUp.OccupiePiano();
                    Console.WriteLine($"Piano:{nearestPianoUp.PianoNumber}, Cell:{nearestPianoUp.nearestNotFullCell.CellName}, Box:{nearestPianoUp.nearestNotFullCell.nearestNotFullBox.Name}");
                }
            }
            else if (nearestPianoDown != null && nearestPianoUp == null)
            {
                nearestPianoDown.OccupiePiano();
                Console.WriteLine($"Piano:{nearestPianoDown.PianoNumber}, Cell:{nearestPianoDown.nearestNotFullCell.CellName}, Box:{nearestPianoDown.nearestNotFullCell.nearestNotFullBox.Name}");
            }
            else if (nearestPianoUp != null && nearestPianoDown == null)
            {
                nearestPianoUp.OccupiePiano();
                Console.WriteLine($"Piano:{nearestPianoUp.PianoNumber}, Cell:{nearestPianoUp.nearestNotFullCell.CellName}, Box:{nearestPianoUp.nearestNotFullCell.nearestNotFullBox.Name}");
            }
            else
            {
                Console.WriteLine("La colonna è completamente occupata.");
            }
            UpdateColumnStatus();
        }

        public void VacateColumn(int pianoNumber, string cellName, string boxName)
        {
            UpdateColumnStatus();
            piani[pianoNumber - 1].VacatePiano(cellName, boxName);
            UpdateColumnStatus();
        }

        public void OptimizeColumn()
        {
            UpdateColumnStatus();
            for (int i = 0; i < 19; i++)
            {
                if (piani[i].IsPianoOccupied == false)
                {
                    for (int j = piani.Length; j > 18; j--)
                    {
                        if (piani[j].IsPianoOccupied == true)
                        {
                            // Sposta l'auto dal piano j al piano i
                            Console.WriteLine($"Spostamento auto da Piano {piani[j].PianoNumber} a Piano {piani[i].PianoNumber}");
                            piani[i].OccupiePiano();
                            piani[j].VacatePiano(piani[j].nearestNotFullCell.CellName, piani[j].nearestNotFullCell.nearestNotFullBox.Name);
                            break;
                        }
                    }
                }
            }
            UpdateColumnStatus();
        }
    }
}
