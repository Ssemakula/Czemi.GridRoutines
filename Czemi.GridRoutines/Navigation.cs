using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Czemi.GridRoutines
{
    public static partial class GridMethods
    {
        public static int NextGridRow(this DataGridView dgv) //returns next selected row
        {
            if (IsEmptyGrid(dgv)) return 0; //if no rows return 0
            int rowIndex = dgv.CurrentRow.Index; //get current selected row
            if (rowIndex < dgv.Rows.Count - 1)
            {
                rowIndex++;
                ClearGridSelection(dgv);
                for (int i = 0; i < dgv.Columns.Count; i++) //Get first visible column
                {
                    if (dgv[i, rowIndex].Visible == true)
                    {
                        dgv.CurrentCell = dgv[i, rowIndex];
                        break;
                    }
                }
                dgv.Rows[rowIndex].Selected = true;
            }
            dgv.FirstDisplayedScrollingRowIndex = rowIndex;
            return rowIndex + 1; //Return position starting from 1
        }

        public static int PrevGridRow(this DataGridView dgv) //returns prev selected row
        {
            if (IsEmptyGrid(dgv)) return 0; //if no rows return 0
            int rowIndex = dgv.CurrentRow.Index; //get current selected row
            if (rowIndex > 0) //Move only if not at first column
            {
                rowIndex--;
                ClearGridSelection(dgv);
                dgv.Rows[rowIndex].Selected = true;
                for (int i = 0; i < dgv.Columns.Count; i++) //Get first visible column
                {
                    if (dgv[i, rowIndex].Visible == true)
                    {
                        dgv.CurrentCell = dgv[i, rowIndex];
                        break;
                    }
                }
            }
            dgv.FirstDisplayedScrollingRowIndex = rowIndex;
            return rowIndex + 1; //Return position starting from 1
        }

        public static int FirstGridRow(this DataGridView dgv) //returns first selected row
        {
            if (IsEmptyGrid(dgv)) return 0; //if no rows return 0
            ClearGridSelection(dgv);
            dgv.Rows[0].Selected = true;
            for (int i = 0; i < dgv.Columns.Count; i++) //Get first visible column
            {
                if (dgv[i, 0].Visible == true)
                {
                    dgv.CurrentCell = dgv[i, 0];
                    break;
                }
            }
            dgv.FirstDisplayedScrollingRowIndex = 0;
            return 1; //Return position starting from 1
        }

        public static int LastGridRow(this DataGridView dgv) //returns last selected row
        {
            if (IsEmptyGrid(dgv)) return 0; //if no rows return 0
            int rowCount = dgv.RowCount;
            ClearGridSelection(dgv);
            dgv.Rows[rowCount - 1].Selected = true;
            for (int i = 0; i < dgv.Columns.Count; i++) //Get first visible column
            {
                if (dgv.Rows[rowCount - 1].Cells[i].Visible == true)
                {
                    dgv.CurrentCell = dgv[i, rowCount - 1];
                    //dgv.CurrentCell = dgv.Rows[rowCount - 1].Cells[i];
                    break;
                }
            }
            dgv.FirstDisplayedScrollingRowIndex = rowCount - 1;
            return rowCount; //Return position starting from 1
        }

        public static void MoveToRow(this DataGridView dgv, int position)
        {
            int curpos = dgv.CurrentCell.RowIndex;

            if (position >= 0 && position < dgv.Rows.Count)
            {
                DataGridViewRow row = dgv.Rows[position - 1];
                DataGridViewCell fistVisibleCell = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                if (fistVisibleCell != null)
                {
                    dgv.CurrentCell = fistVisibleCell;
                    dgv.FirstDisplayedScrollingRowIndex = position - 1;
                }
            }
            else
                dgv.FirstDisplayedScrollingRowIndex = curpos;
        }
    }
}