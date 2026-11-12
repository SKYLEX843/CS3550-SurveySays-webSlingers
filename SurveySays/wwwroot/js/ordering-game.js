// Daniel Endara Guarderas
// Prameswara Wardhana
//
// Ordering Game board: moves a category up or down inside the list.
//
// Each <li> contains a hidden input named OrderedCategoryIds. When the form
// is submitted, the browser sends those inputs in the order they appear in
// the page, so moving a <li> is all it takes to change the submitted order.
// The server still validates the order and calculates the score itself.

(() => {
  const list = document.querySelector('#ordering-list');
  const status = document.querySelector('#ordering-status');

  if (!list) {
    return;
  }

  // Renumber the badges and disable buttons that cannot move any further.
  function refresh() {
    const items = Array.from(list.children);

    items.forEach((item, index) => {
      item.querySelector('.rank-badge').textContent = String(index + 1);
      item.querySelector('.move-up').disabled = index === 0;
      item.querySelector('.move-down').disabled = index === items.length - 1;
    });
  }

  // One listener on the list handles every button (event delegation).
  list.addEventListener('click', (event) => {
    const button = event.target.closest('button[data-direction]');

    if (!button || !list.contains(button)) {
      return;
    }

    const item = button.closest('li');
    const direction = button.dataset.direction;

    if (direction === 'up' && item.previousElementSibling) {
      list.insertBefore(item, item.previousElementSibling);
    } else if (direction === 'down' && item.nextElementSibling) {
      list.insertBefore(item.nextElementSibling, item);
    }

    refresh();

    // Keep keyboard focus on the moved item's button. If that button is now
    // disabled (the item reached the top or bottom), focus the other one.
    const wanted = item.querySelector(
      direction === 'up' ? '.move-up' : '.move-down');
    const fallback = item.querySelector(
      direction === 'up' ? '.move-down' : '.move-up');
    (wanted.disabled ? fallback : wanted).focus();

    // Tell screen-reader users what happened.
    const position = Array.from(list.children).indexOf(item) + 1;
    status.textContent = `${item.dataset.name} is now in position ${position}.`;
  });

  refresh();
})();
