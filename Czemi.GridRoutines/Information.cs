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
        public static bool IsEmptyGrid(this DataGridView dgv)  //Returns true if dgv is empty
        {
            return dgv.Rows.Count == 0;
        }

        public static bool IsLastRow(this DataGridView dgv)
        {
            if (IsEmptyGrid(dgv)) return true;
            int rowCount = dgv.RowCount;

            if (dgv.CurrentCell == null)
            {
                return false;
            }

            if (dgv.CurrentCell.RowIndex == rowCount - 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool IsFirstRow(this DataGridView dgv)
        {
            if (IsEmptyGrid(dgv)) return true;

            if (dgv.CurrentCell == null)
            {
                return false;
            }

            if (dgv.CurrentCell.RowIndex == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool IsMiddleRows(this DataGridView dgv)
        {
            if (IsEmptyGrid(dgv)) return false;
            if (IsFirstRow(dgv) || IsLastRow(dgv)) return false;
            return true;
        }

        public static int GridUniqueCount(this DataGridView dgv, string columnName, bool ignoreCase = false)
        {
            int columnIndex = dgv.Columns[columnName].Index;

            return dgv.GridUniqueCount(columnIndex, ignoreCase);
        }

        public static int GridUniqueCount(this DataGridView dgv, int columnIndex, bool ignoreCase = false)
        {
            var values = dgv.Rows
                .Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow) // skip the new row placeholder
                .Select(r => r.Cells[columnIndex].Value)
                .Where(v => v != null && v != DBNull.Value); // optional: ignore null/empty
            if (ignoreCase)
            {
                return values
                    .Select(v => v.ToString())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count();
            }
            else
            {
                return values.Distinct().Count();
            }
        }

        public static int CountUniqueGridItems(this DataGridView dgv, string columnName)
        {
            if (!dgv.Columns.Contains(columnName))
                return -1;

            int columnIndex = dgv.Columns[columnName].Index;
            return dgv.CountUniqueGridItems(columnIndex);
        }

        public static int CountUniqueGridItems(this DataGridView dgv, int columnIndex)
        {
            if (dgv == null)
            {
                throw new ArgumentNullException(nameof(dgv));
            }

            HashSet<object> uniqueValues = new HashSet<object>();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                var value = row.Cells[columnIndex].Value;
                if (value != null && value != DBNull.Value)
                    uniqueValues.Add(value);
            }

            return uniqueValues.Count;
        }

        public static async Task<int> CountUniqueAsync(this DataGridView dgv, string columnName)
        {
            if (!dgv.Columns.Contains(columnName))
                return -1;

            int columnIndex = dgv.Columns[columnName].Index;
            return await dgv.CountUniqueAsync(columnIndex);
        }

        public static async Task<int> CountUniqueAsync(this DataGridView dgv, int columnIndex)
        {
            if (dgv == null) throw new ArgumentNullException(nameof(dgv));

            return await Task.Run(() =>
            {
                HashSet<object> uniqueValues = new HashSet<object>();

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;

                    var value = row.Cells[columnIndex].Value;
                    if (value != null && value != DBNull.Value)
                        uniqueValues.Add(value);
                }

                return uniqueValues.Count;
            }).ConfigureAwait(false);
        }
    }
}