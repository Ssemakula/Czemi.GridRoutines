using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Czemi.GridRoutines
{
    public static partial class GridMethods
    {
        public static object GetCellValue(this DataGridView dgv, string _columnName, int _rowIndex)
        {
            object cellValue = dgv.Rows[_rowIndex].Cells[_columnName].Value;
            return cellValue;
        }

        public static object GetValue(this DataGridView dgv, string _columnIndex) //Get value using column name
        {
            if (IsEmptyGrid(dgv))  //if none return null (alsways check if GetInRef() returns 0)
            {
                return null;
            }
            //DataGridViewRow row = dgv.Rows[rowIndex];
            //DataGridViewCell cell = row.Cells[_columnIndex];
            object cellValue;
            if (dgv.SelectedRows.Count > 0) //have to select a full row...
            {
                int selectedRow = dgv.SelectedRows[0].Index; //Get the index of the first selected row
                object rowValue = GetCellValue(dgv, _columnIndex, selectedRow);
                cellValue = rowValue;
            }
            else if (dgv.SelectedCells.Count > 0) //Selected a cell
            {
                int selectedRow = dgv.SelectedCells[0].RowIndex; //Get the row index of the first selected cell
                object rowValue = GetCellValue(dgv, _columnIndex, selectedRow);
                cellValue = rowValue;
            }
            else
            {
                cellValue = null;
            }
            return cellValue;
        }

        public static object GetValue(this DataGridView dgv, int _columnIndex) //Get value using column index
        {
            int rowIndex = 0; //int columnIndex = 0;
            if (IsEmptyGrid(dgv))  //if none return 0 (alsways check if GetInRef() returns 0)
            {
                return null;
            }
            DataGridViewRow row = dgv.Rows[rowIndex];
            DataGridViewCell cell = row.Cells[_columnIndex];
            object cellValue;
            if (dgv.SelectedRows.Count > 0) //have to select a full row...
            {
                DataGridViewRow selectedRow = dgv.SelectedRows[0];
                object rowValue = selectedRow.Cells[_columnIndex].Value;
                cellValue = rowValue;
            }
            else if (dgv.SelectedCells.Count > 0) //Selected a cell
            {
                cell = dgv.SelectedCells[0];
                row = dgv.Rows[cell.RowIndex];
                cellValue = row.Cells[_columnIndex].Value;
            }
            else
            {
                cellValue = null;
            }
            return cellValue;
        }

        public static int GetIntRef(this DataGridView dgv, int _columnIndex) //Get integer value using column index
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(cellValue);
            }
        }

        public static int GetIntRef(this DataGridView dgv, string _columnIndex) //Get integer value using column name
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(cellValue);
            }
        }

        public static long GetLongRef(this DataGridView dgv, int _columnIndex) //Get integer value using column index
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt64(cellValue);
            }
        }

        public static long GetLongRef(this DataGridView dgv, string _columnIndex) //Get integer value using column name
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt64(cellValue);
            }
        }

        public static byte GetByteRef(this DataGridView dgv, int _columnIndex) //Get integer value using column index
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToByte(cellValue);
            }
        }

        public static byte GetByteRef(this DataGridView dgv, string _columnIndex) //Get integer value using column name
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            if (cellValue == null)
            {
                return 0;
            }
            else
            {
                return Convert.ToByte(cellValue);
            }
        }

        public static string GetStringRef(this DataGridView dgv, int _columnIndex) //Get string value using column index
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            return cellValue?.ToString() ?? "";
        }

        public static string GetStringRef(this DataGridView dgv, string _columnIndex) //Get string value using column name
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            return cellValue?.ToString() ?? "";
        }

        public static double GetDoubleRef(this DataGridView dgv, int _columnIndex) //Get double value using column index
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            if (cellValue == null)
            {
                return 0D;
            }
            else
            {
                return Convert.ToDouble(cellValue);
            }
        }

        public static double GetDoubleRef(this DataGridView dgv, string _columnIndex) //Get double value using colum name
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            if (cellValue == null)
            {
                return 0D;
            }
            else
            {
                return Convert.ToDouble(cellValue);
            }
        }

        public static decimal GetDecimalRef(this DataGridView dgv, string _columnIndex) //Get decimal value using column name
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            if (cellValue == null)
            {
                return 0M;
            }
            else
            {
                return Convert.ToDecimal(cellValue);
            }
        }

        public static decimal GetDecimalRef(this DataGridView dgv, int _columnIndex) //Get decimal value using column index
        {
            object cellValue;

            cellValue = GetValue(dgv, _columnIndex);

            if (cellValue == null)
            {
                return 0M;
            }
            else
            {
                return Convert.ToDecimal(cellValue);
            }
        }
    }
}