using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace UI
{
    internal static class GridSortHelper
    {
        private sealed class SortState
        {
            public string? Column;
            public bool Descending;
        }

        private static readonly ConditionalWeakTable<DataGridView, SortState> states = new();

        public static void Enable(DataGridView grid)
        {
            if (states.TryGetValue(grid, out _)) return;
            states.Add(grid, new SortState());

            foreach (DataGridViewColumn column in grid.Columns)
                column.SortMode = DataGridViewColumnSortMode.Programmatic;
            grid.ColumnAdded += (s, e) => e.Column.SortMode = DataGridViewColumnSortMode.Programmatic;
            grid.ColumnHeaderMouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left) SortBy(grid, grid.Columns[e.ColumnIndex]);
            };
            // searching or refreshing loads new data: keep the chosen sort, and start on the first row as the forms expect
            grid.DataSourceChanged += (s, e) => Apply(grid, keepCurrent: false);
        }

        // Opens the grid sorted by this ID column, highest number first, until a header is clicked.
        public static void StartWithHighestId(DataGridView grid, string idColumn) => StartWith(grid, idColumn, descending: true);

        // Same, lowest first.
        public static void StartWithLowest(DataGridView grid, string column) => StartWith(grid, column, descending: false);

        private static void StartWith(DataGridView grid, string column, bool descending)
        {
            Enable(grid);
            if (!states.TryGetValue(grid, out var state)) return;
            state.Column = column;
            state.Descending = descending;
        }

        private static void SortBy(DataGridView grid, DataGridViewColumn column)
        {
            if (string.IsNullOrEmpty(column.DataPropertyName) || !states.TryGetValue(grid, out var state)) return;

            state.Descending = state.Column == column.DataPropertyName
                ? !state.Descending
                : column.ValueType != typeof(string);
            state.Column = column.DataPropertyName;
            Apply(grid, keepCurrent: true);
        }

        private static void Apply(DataGridView grid, bool keepCurrent)
        {
            if (grid.DataSource == null || !states.TryGetValue(grid, out var state) || state.Column == null) return;

            var column = grid.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.DataPropertyName == state.Column);
            if (column == null) return;

            object? current = keepCurrent ? grid.CurrentRow?.DataBoundItem : null;

            if (grid.DataSource is DataTable table)
                table.DefaultView.Sort = $"[{state.Column}] {(state.Descending ? "DESC" : "ASC")}";
            else if (grid.DataSource is IList list)
                SortList(grid, list, state);
            else
                return;

            foreach (DataGridViewColumn c in grid.Columns)
                c.HeaderCell.SortGlyphDirection = c != column ? SortOrder.None
                    : state.Descending ? SortOrder.Descending : SortOrder.Ascending;

            Reselect(grid, current);
        }

        // Sorted in place, so a form holding the same list stays in step with the rows on screen.
        private static void SortList(DataGridView grid, IList list, SortState state)
        {
            if (list.Count > 1)
            {
                var property = TypeDescriptor.GetProperties(list[0]!)[state.Column!];
                if (property == null) return;

                // IDs compare by their number, so APP-1000 is higher than APP-999
                var options = CompareOptions.IgnoreCase;
                if (state.Column!.EndsWith("Id")) options |= CompareOptions.NumericOrdering;
                var comparer = Comparer<object?>.Create((a, b) => Compare(a, b, options));
                var items = list.Cast<object>().ToList();
                var sorted = (state.Descending
                    ? items.OrderByDescending(i => property.GetValue(i), comparer)
                    : items.OrderBy(i => property.GetValue(i), comparer)).ToList();

                for (int i = 0; i < sorted.Count; i++) list[i] = sorted[i];
            }

            if (grid.BindingContext?[list] is CurrencyManager manager) manager.Refresh();
        }

        private static int Compare(object? a, object? b, CompareOptions options) =>
            a is string x && b is string y
                ? CultureInfo.CurrentCulture.CompareInfo.Compare(x, y, options)
                : Comparer.Default.Compare(a, b);

        // Keeps the same record selected and always raises SelectionChanged, so Modify and Delete
        // never act on a record other than the highlighted one.
        private static void Reselect(DataGridView grid, object? item)
        {
            var cell = grid.Columns.GetFirstColumn(DataGridViewElementStates.Visible);
            if (cell == null || grid.Rows.Count == 0) return;

            var row = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => ReferenceEquals(r.DataBoundItem, item))
                ?? grid.Rows[0];

            // current row first: SelectionChanged handlers read CurrentRow
            grid.CurrentCell = row.Cells[cell.Index];
            grid.ClearSelection();
            row.Selected = true;
        }
    }
}
