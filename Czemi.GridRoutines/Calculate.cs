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
        public static decimal GetDecimalColumnTotals(this DataGridView dgv, string _columnName)
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToDecimal(value);
                    }
                }
            }
            return total;
        }

        public static decimal GetDecimalColumnTotals(this DataGridView dgv, int _columnName)
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToDecimal(value);
                    }
                }
            }
            return total;
        }

        public static double GetDoubleColumnTotals(this DataGridView dgv, string _columnName)
        {
            double total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToDouble(value);
                    }
                }
            }
            return total;
        }

        public static double GetDoubleColumnTotals(this DataGridView dgv, int _columnName)
        {
            double total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToDouble(value);
                    }
                }
            }
            return total;
        }

        public static int GetIntColumnTotals(this DataGridView dgv, string _columnName)
        {
            int total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToInt32(value);
                    }
                }
            }
            return total;
        }

        public static int GetIntColumnTotals(this DataGridView dgv, int _columnName)
        {
            int total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToInt32(value);
                    }
                }
            }
            return total;
        }

        public static long GetLongColumnTotals(this DataGridView dgv, string _columnName)
        {
            long total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToInt64(value);
                    }
                }
            }
            return total;
        }

        public static long GetLongColumnTotals(this DataGridView dgv, int _columnName)
        {
            long total = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                // Check if the row is not a new row
                if (!row.IsNewRow)
                {
                    // Try to get the values from the cells
                    object value = row.Cells[_columnName].Value;
                    if (value != null)
                    {
                        total += Convert.ToInt64(value);
                    }
                }
            }
            return total;
        }
    }
}