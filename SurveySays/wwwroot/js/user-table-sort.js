// Daniel Endara Guarderas
// Prameswara Wardhana
//
// Admin Dashboard: click a column heading to sort the users table.
// Text columns sort alphabetically and number columns sort numerically.
// Clicking the same heading again reverses the order.

(() => {
  const table = document.querySelector('#user-table');

  if (!table) {
    return;
  }

  const tbody = table.querySelector('tbody');
  const headings = Array.from(table.querySelectorAll('thead th'));
  let sortedColumn = -1;
  let direction = 1;

  function cellText(row, column) {
    return row.cells[column].textContent.trim();
  }

  function sortBy(column, type) {
    direction = column === sortedColumn ? -direction : 1;
    sortedColumn = column;

    const rows = Array.from(tbody.querySelectorAll('tr'));

    rows.sort((a, b) => {
      const first = cellText(a, column);
      const second = cellText(b, column);

      if (type === 'number') {
        return (Number(first) - Number(second)) * direction;
      }

      return first.localeCompare(second, undefined, { sensitivity: 'base' }) * direction;
    });

    // Appending an element that is already in the page moves it, so this
    // re-orders the existing rows without copying them.
    rows.forEach((row) => tbody.append(row));

    // Tell assistive technology which column is sorted and how.
    headings.forEach((heading, index) => {
      heading.setAttribute(
        'aria-sort',
        index === column ? (direction === 1 ? 'ascending' : 'descending') : 'none');
    });
  }

  table.querySelectorAll('thead button[data-type]').forEach((button) => {
    button.addEventListener('click', () => {
      const column = button.closest('th').cellIndex;
      sortBy(column, button.dataset.type);
    });
  });
})();
