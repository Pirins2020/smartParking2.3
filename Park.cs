using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace smartParking2._3
{
    public class Park
    {
        public Column[] columns = new Column[10];
        public Park()
        {
            for (int i = 0; i < columns.Length; i++)
            {
                columns[i] = new Column(i + i);
            }
        }

        public void Parking(int column)
        { 
            columns[column - 1].OccupieColumn();
        }

        public void VacateParking(int column, int pianoNumber, string cellName, string boxName)
        {
            columns[column - 1].VacateColumn( pianoNumber,  cellName,  boxName);
        }

        public void OptimizePark()
        {
            for (int i = 0; i < columns.Length; i++)
            {
                for (int j = 0; j < columns[i].piani.Length; j++)
                {
                    if (columns[i].piani[j].IsPianoOccupied == false)
                    {
                        columns[i].piani[j].VacatePiano("SUD", "EST");
                        columns[i].piani[j].VacatePiano("SUD", "OVEST");
                        columns[i].piani[j].VacatePiano("NORD", "EST");
                        columns[i].piani[j].VacatePiano("NORD", "OVEST");
                    }
                }
            }
        }


    }

    
}
