// Daniel Endara Guarderas
// Prameswara Wardhana
//
// NEW (A10): Survey Feud guesses without reloading the page.
//
// Progressive enhancement: Views/Feud/Index.cshtml already has a normal form
// that posts to /Feud/Guess and works on its own. This script, loaded only
// while the game can be played, takes over the submit event, sends the
// guess as JSON to POST /api/v1/feud/guesses, and updates the page from the
// server's reply. If the script does not load, the form still works.
//
// The script makes NO game decisions. Whether a guess matches, strikes,
// points, scores, and game over all come from the server's reply. Server
// text is always written with textContent (never innerHTML), so it can
// never be run as HTML.

(() => {
  const form = document.querySelector('#feud-form');

  // No form (game over or no round) or a very old browser: do nothing and
  // let the plain HTML form do its job.
  if (!form || !window.fetch) {
    return;
  }

  const input = form.querySelector('#guess-input');
  const button = form.querySelector('button[type="submit"]');
  const tokenInput = form.querySelector('input[name="__RequestVerificationToken"]');
  const questionInput = form.querySelector('input[name="QuestionId"]');

  const board = document.querySelector('#feud-board');
  const statusLine = document.querySelector('#feud-status');
  const errorBox = document.querySelector('#feud-error');

  // If any hook is missing, keep the plain form instead of half-working.
  if (!input || !button || !tokenInput || !questionInput || !board || !statusLine || !errorBox) {
    return;
  }

  const token = tokenInput.value;
  const questionId = Number(questionInput.value);
  let busy = false;

  // -------------------------------------------------------------------
  // Small helpers
  // -------------------------------------------------------------------

  // Disables the button while a request is in flight. The input stays
  // enabled so keyboard focus is not lost.
  function setBusy(isBusy) {
    busy = isBusy;
    button.disabled = isBusy;
  }

  // Writes a message into the polite live region. Clearing it first and
  // writing a moment later makes screen readers announce the message even
  // when it is the same text as last time.
  function announce(message) {
    statusLine.textContent = '';
    window.setTimeout(() => {
      statusLine.textContent = message;
    }, 100);
  }

  // The error box is always in the page (role="alert") and simply empty
  // when there is no error; a CSS :empty rule makes it take no space.
  // Only its text changes, so screen readers announce the new message.
  function showError(message) {
    errorBox.textContent = message;
  }

  function hideError() {
    errorBox.textContent = '';
  }

  // Reads the reply as JSON. Some errors (for example a bad anti-forgery
  // token) have an empty body, so this returns null instead of failing.
  async function readJson(response) {
    try {
      const text = await response.text();
      return text ? JSON.parse(text) : null;
    } catch {
      return null;
    }
  }

  // A message for errors whose reply has no JSON body.
  function fallbackMessage(status) {
    if (status === 400) {
      return 'Your session may have expired. Reload the page and try again.';
    }
    if (status === 401) {
      return 'You are signed out. Sign in again to keep playing.';
    }
    return 'Something went wrong. Please try again.';
  }

  // -------------------------------------------------------------------
  // Updating the page from the server's reply
  // -------------------------------------------------------------------

  // Turns a hidden slot into a revealed one, built with createElement and
  // textContent: "Answer 1: Sunscreen, 7 points  ✓ Found".
  function showAnswer(li, answer) {
    li.className = answer.foundByYou ? 'slot slot-found' : 'slot slot-missed';
    li.replaceChildren();

    const text = document.createElement('span');
    text.className = 'slot-text';
    const name = document.createElement('strong');
    name.textContent = answer.name;
    text.append(`Answer ${answer.rank}: `, name, `, ${answer.points} points`);

    const label = document.createElement('span');
    label.className = 'slot-label';
    const mark = document.createElement('span');
    mark.setAttribute('aria-hidden', 'true');
    mark.textContent = answer.foundByYou ? '✓' : '✗';
    label.append(mark, answer.foundByYou ? ' Found' : ' Not found');

    li.append(text, label);

    // The animation itself is in the CSS and only runs if the user has
    // not asked for reduced motion.
    li.classList.add('slot-reveal');
  }

  // Reveals every answer in the reply that is still hidden on the page.
  // Returns the answers the player just found (used for the history row).
  function updateBoard(reply) {
    const newlyFound = [];

    for (const answer of reply.revealed) {
      const li = board.querySelector(`li[data-rank="${answer.rank}"]`);

      if (li && li.classList.contains('slot-hidden')) {
        showAnswer(li, answer);

        if (answer.foundByYou) {
          newlyFound.push(answer);
        }
      }
    }

    return newlyFound;
  }

  function updateScore(reply) {
    document.querySelector('#feud-score').textContent = String(reply.score);
    document.querySelector('#feud-strikes').textContent = `${reply.strikes} of ${reply.maxStrikes}`;
    document.querySelector('#feud-strike-marks').textContent = '✗'.repeat(reply.strikes);
  }

  // Adds one row to "Your guesses". The labels match the ones the server
  // writes in FeudService.GetPlayerStateAsync, so the table looks the same
  // after a reload.
  function addGuessRow(guessText, outcome, newlyFound) {
    let result = 'Already on the board';
    if (outcome === 'strike') {
      result = '✗ Strike';
    } else if (outcome === 'revealed' && newlyFound.length > 0) {
      result = `✓ ${newlyFound[0].name}`;
    }

    const body = document.querySelector('#feud-guesses-body');
    const row = document.createElement('tr');

    const number = document.createElement('td');
    number.textContent = String(body.rows.length + 1);

    const guessCell = document.createElement('th');
    guessCell.scope = 'row';
    guessCell.className = 'fw-normal';
    guessCell.textContent = guessText;

    const resultCell = document.createElement('td');
    resultCell.textContent = result;

    row.append(number, guessCell, resultCell);
    body.append(row);
    document.querySelector('#feud-guesses').hidden = false;
  }

  // The game is over: show the game-over box instead of the form and move
  // keyboard focus to its heading so screen-reader users land there.
  function finishGame(reply) {
    document.querySelector('#board-heading').textContent = 'Final board';
    document.querySelector('#feud-guess-card').hidden = true;

    document.querySelector('#gameover-score').textContent = String(reply.score);
    document.querySelector('#gameover-found').textContent =
      String(reply.revealed.filter((a) => a.foundByYou).length);

    document.querySelector('#feud-gameover').hidden = false;
    document.querySelector('#gameover-heading').focus();
  }

  // Applies a successful (200) reply: revealed, duplicate, or strike.
  function applyReply(reply, guessText) {
    const newlyFound = updateBoard(reply);
    updateScore(reply);
    addGuessRow(guessText, reply.outcome, newlyFound);
    announce(reply.message);

    if (reply.isComplete) {
      finishGame(reply);
    } else {
      input.value = '';
      setBusy(false);
      input.focus();
    }
  }

  // -------------------------------------------------------------------
  // The submit handler
  // -------------------------------------------------------------------

  form.addEventListener('submit', async (event) => {
    event.preventDefault();

    if (busy) {
      return; // ignore double clicks and repeated Enter presses
    }

    setBusy(true);
    hideError();

    // The message from a previous no-JavaScript guess is now out of date.
    document.querySelector('#feud-message')?.remove();
    input.setAttribute('aria-describedby', 'guess-help');

    const guessText = input.value.trim();
    let response;

    try {
      response = await fetch('/api/v1/feud/guesses', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'RequestVerificationToken': token,
        },
        body: JSON.stringify({ questionId, guess: input.value }),
      });
    } catch {
      showError('Could not reach the server. Check your connection and try again.');
      setBusy(false);
      input.focus();
      return;
    }

    const reply = await readJson(response);

    try {
      if (response.ok && reply) {
        applyReply(reply, guessText);
        return;
      }

      // 400, 404, 409, or anything else: show why, in the alert box.
      showError((reply && reply.message) || fallbackMessage(response.status));

      // A 409 reply carries the finished board; show it instead of a form
      // that can no longer be used.
      if (reply && reply.isComplete) {
        updateBoard(reply);
        updateScore(reply);
        finishGame(reply);
      } else {
        setBusy(false);
        input.focus();
      }
    } catch {
      // A bug while updating the page: reload, so the server's own
      // (no-JavaScript) page shows the true state.
      window.location.reload();
    }
  });
})();
