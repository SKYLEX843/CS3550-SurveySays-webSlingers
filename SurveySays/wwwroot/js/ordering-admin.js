// Daniel Endara Guarderas
// Prameswara Wardhana
//
// Admin Ordering Game page: filter the <select> of eligible questions as the
// administrator types. The filter box is not part of the form; only the
// selected option's value is submitted.

(() => {
  const filter = document.querySelector('#question-filter');
  const select = document.querySelector('#question-select');
  const reviewButton = document.querySelector('#review-button');

  if (!filter || !select) {
    return;
  }

  // Remember every real option once, so filtering can rebuild the list from
  // the full set (and work in every browser, including Safari, which cannot
  // hide individual <option> elements).
  const allQuestions = Array.from(select.querySelectorAll('option')).map(
    (option) => ({ value: option.value, text: option.textContent }));

  // The disabled placeholder shown when nothing matches. It exists only
  // while the filter matches zero questions.
  let dummyOption = null;

  function showMatches(matches) {
    // Remove the real options, then create and append the matching ones.
    Array.from(select.querySelectorAll('option:not([data-dummy])'))
      .forEach((option) => option.remove());

    matches.forEach((question) => {
      const option = document.createElement('option');
      option.value = question.value;
      option.textContent = question.text;
      select.append(option);
    });
  }

  function applyFilter() {
    const term = filter.value.trim().toLowerCase();

    const matches = allQuestions.filter((question) =>
      question.text.toLowerCase().includes(term));

    showMatches(matches);

    if (matches.length === 0 && !dummyOption) {
      dummyOption = document.createElement('option');
      dummyOption.dataset.dummy = 'true';
      dummyOption.disabled = true;
      dummyOption.textContent = 'No approved questions match your filter.';
      select.append(dummyOption);
    } else if (matches.length > 0 && dummyOption) {
      dummyOption.remove();
      dummyOption = null;
    }

    // Pick the first match so Review always has something valid selected.
    if (matches.length > 0) {
      select.selectedIndex = 0;
    }

    if (reviewButton) {
      reviewButton.disabled = matches.length === 0;
    }
  }

  filter.addEventListener('input', applyFilter);
})();
