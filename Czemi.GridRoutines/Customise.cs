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
        public static void SetGridUI(Dictionary<string, Dictionary<string, object>> dispColumns, DataGridView dgv)
        {
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                if (!dispColumns.TryGetValue(column.Name, out var settings))
                {
                    column.DisplayIndex = dgv.ColumnCount - 1; //After last expected display
                    column.Visible = false;
                }
            }
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                if (dispColumns.TryGetValue(column.Name, out var settings))
                {
                    SetColumnProperties(column, settings);
                }
            }
        }

        public static void SetGridUI(this DataGridView dgv, Dictionary<string, Dictionary<string, object>> dispColumns)
        {
            SetGridUI(dispColumns, dgv);
        }

        public static void SetColumnProperties(DataGridViewColumn column, Dictionary<string, object> settings)
        {
            foreach (var setting in settings)
            {
                var propertyNameParts = setting.Key.Split('.');
                SetNestedProperty(column, propertyNameParts, 0, setting.Value);
            }
        }

        private static void SetNestedProperty(object target, string[] propertyNameParts, int index, object value)
        {
            if (index == propertyNameParts.Length - 1)
            {
                // Base case: set the property value
                var property = target.GetType().GetProperty(propertyNameParts[index]);
                if (property != null && property.CanWrite)
                {
                    property.SetValue(target, value);
                }
            }
            else
            {
                // Recursive case: access the nested property
                var property = target.GetType().GetProperty(propertyNameParts[index]);
                if (property != null)
                {
                    var nestedTarget = property.GetValue(target);
                    if (nestedTarget != null)
                    {
                        SetNestedProperty(nestedTarget, propertyNameParts, index + 1, value);
                    }
                }
            }
        }
    }
}