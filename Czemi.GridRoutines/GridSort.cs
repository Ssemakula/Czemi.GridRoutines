using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Czemi.GridRoutines
{
    /// <summary>
    /// Provides sorting functionality for a DataGridView using either a BindingSource or DataView as the data source.
    /// Enables programmatic multi-column sorting and updates sort indicators in the grid's column headers.
    /// </summary>
    /// <remarks>GridSort allows users to sort columns by clicking on the column headers. Clicking a header
    /// toggles the sort direction for that column, while double-clicking removes the sort for that column. The class
    /// supports multi-column sorting and updates the sort glyphs to reflect the current sort order and priority. An
    /// optional action can be specified to execute after sorting is applied. This class is intended for use with
    /// data-bound DataGridView controls in Windows Forms applications.</remarks>
    public class GridSort
    {
        private readonly DataGridView _grid;
        private readonly BindingSource _bindingSource;
        private readonly DataView _dataView;
        private readonly Action _afterSortAction;

        private readonly List<SortDefinition> _sortDefinitions = new List<SortDefinition>();

        private class SortDefinition
        {
            public string Column { get; set; }
            public bool Descending { get; set; }
        }

        public GridSort(
            DataGridView grid,
            BindingSource bindingSource,
            Action afterSortAction = null,
            bool autoHandleDataBinding = true)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _bindingSource = bindingSource ?? throw new ArgumentNullException(nameof(bindingSource));
            _afterSortAction = afterSortAction;

            GridSortInit(grid, afterSortAction, autoHandleDataBinding);
        }

        public GridSort(
            DataGridView grid,
            DataView dataView,
            Action afterSortAction = null,
            bool autoHandleDataBinding = true)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _dataView = dataView ?? throw new ArgumentNullException(nameof(dataView));
            _afterSortAction = afterSortAction;

            GridSortInit(_grid, afterSortAction, autoHandleDataBinding);
        }

        public void ClearSort()
        {
            _sortDefinitions.Clear();
            if (_bindingSource != null) _bindingSource.RemoveSort();
            if (_dataView != null) _dataView.Sort = string.Empty;
            _sortDefinitions.Clear();
            _afterSortAction?.Invoke();
            UpdateSortGlyphs();
        }

        private void GridSortInit(DataGridView grid, Action afterSortAction = null, bool autoHandleDataBinding = true)
        {
            SetAllColumnsToProgrammatic();

            _grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                // Alignment = DataGridViewContentAlignment.MiddleCenter,
                Font = _grid.Font,
                WrapMode = DataGridViewTriState.True
            };
            _grid.ColumnHeaderMouseClick += OnHeaderClick;
            _grid.ColumnHeaderMouseDoubleClick += OnHeaderDoubleClick;
            _grid.CellPainting += OnCellPainting;

            if (autoHandleDataBinding)
            {
                _grid.DataBindingComplete += Grid_DataBindingComplete;
            }
        }

        /// <summary>
        /// Sets all columns to Programmatic sort mode. Call this after data source changes if autoHandleDataBinding is disabled.
        /// </summary>
        private void SetAllColumnsToProgrammatic()
        {
            foreach (DataGridViewColumn col in _grid.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.Programmatic;
            }
        }

        private void Grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            SetAllColumnsToProgrammatic();
        }

        private void OnHeaderClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var column = _grid.Columns[e.ColumnIndex];

            if (column.SortMode == DataGridViewColumnSortMode.NotSortable)
                return;

            if (string.IsNullOrWhiteSpace(column.DataPropertyName))
                return;

            var existing = _sortDefinitions
                .FirstOrDefault(s => s.Column == column.DataPropertyName);

            if (existing == null)
            {
                _sortDefinitions.Add(new SortDefinition
                {
                    Column = column.DataPropertyName,
                    Descending = false
                });
            }
            else
            {
                // Has sort definition, toggle direction
                existing.Descending = !existing.Descending;
            }

            ApplySort();

            column.HeaderCell.SortGlyphDirection =
                SortOrder.Ascending;
        }

        private void OnHeaderDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var column = _grid.Columns[e.ColumnIndex];

            if (column.SortMode == DataGridViewColumnSortMode.NotSortable)
                return;

            _sortDefinitions.RemoveAll(s =>
                s.Column == column.DataPropertyName);

            ApplySort();
        }

        private void ApplySort()
        {
            if (_sortDefinitions.Count == 0)
            {
                _bindingSource?.RemoveSort();
                if (_dataView != null) _dataView.Sort = string.Empty;
            }
            else
            {
                var sortString = string.Join(", ",
                    _sortDefinitions.Select(s =>
                        $"{s.Column} {(s.Descending ? "DESC" : "ASC")}"));

                if (_bindingSource != null) _bindingSource.Sort = sortString;
                if (_dataView != null) _dataView.Sort = sortString;
            }

            _grid.Invalidate();

            _afterSortAction?.Invoke();
        }


        private void UpdateSortGlyphs()
        {
            // Clear all glyphs first
            foreach (DataGridViewColumn col in _grid.Columns)
            {
                col.HeaderCell.SortGlyphDirection = SortOrder.None;
            }

            // Apply glyphs for sorted columns
            foreach (var sort in _sortDefinitions)
            {
                var column = _grid.Columns
                    .Cast<DataGridViewColumn>()
                    .FirstOrDefault(c => c.DataPropertyName == sort.Column);

                if (column != null)
                {
                    column.HeaderCell.SortGlyphDirection =
                        sort.Descending
                            ? SortOrder.Descending
                            : SortOrder.Ascending;
                }
            }
        }

        private void OnCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex == -1 && e.ColumnIndex >= 0) // Header row
            {
                e.PaintBackground(e.ClipBounds, false);

                var column = _grid.Columns[e.ColumnIndex];

                var sortInfo = _sortDefinitions
                    .Select((s, index) => new { s, index })
                    .FirstOrDefault(x => x.s.Column == column.DataPropertyName);

                string headerText = column.HeaderText;

                if (sortInfo != null)
                {
                    int priority = sortInfo.index + 1;
                    string arrow = sortInfo.s.Descending ? "▼" : "▲";

                    headerText = $"{arrow}{priority}  " + headerText;
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    headerText,
                    e.CellStyle.Font,
                    e.CellBounds,
                    e.CellStyle.ForeColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.WordBreak);

                e.Handled = true;
            }
        }
    }
}
