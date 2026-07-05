/* ============================================================
   SecurePass — Password Generator Logic
   Organised into reusable, well-commented functions.
   No libraries — pure vanilla JavaScript.
   ============================================================ */

// ─── DOM References ──────────────────────────────────────────
const passwordOutput  = document.getElementById('password-output');
const lengthSlider    = document.getElementById('length-slider');
const lengthValue     = document.getElementById('length-value');
const btnGenerate     = document.getElementById('btn-generate');
const btnRegenerate   = document.getElementById('btn-regenerate');
const btnCopy         = document.getElementById('btn-copy');
const copyIcon        = document.getElementById('copy-icon');
const checkIcon       = document.getElementById('check-icon');
const strengthBar     = document.getElementById('strength-bar');
const strengthLabel   = document.getElementById('strength-label');
const entropyLabel    = document.getElementById('entropy-label');
const strengthSection = document.querySelector('.strength-section');
const checkboxGrid    = document.querySelector('.checkbox-grid');
const toast           = document.getElementById('toast');
const toastMessage    = document.getElementById('toast-message');
const themeToggle     = document.getElementById('theme-toggle');
const themeIcon       = document.getElementById('theme-icon');

// Checkbox references
const optUppercase = document.getElementById('opt-uppercase');
const optLowercase = document.getElementById('opt-lowercase');
const optNumbers   = document.getElementById('opt-numbers');
const optSymbols   = document.getElementById('opt-symbols');

// ─── Character Sets ──────────────────────────────────────────
const CHAR_SETS = {
  uppercase: 'ABCDEFGHIJKLMNOPQRSTUVWXYZ',
  lowercase: 'abcdefghijklmnopqrstuvwxyz',
  numbers:   '0123456789',
  symbols:   '!@#$%^&*()_+-=[]{}|;:,.<>?/~`'
};

// ─── Utility: Get cryptographically random integer ──────────
/**
 * Returns a random integer between 0 (inclusive) and max (exclusive)
 * using the Web Crypto API for better randomness.
 */
function getSecureRandomInt(max) {
  const array = new Uint32Array(1);
  crypto.getRandomValues(array);
  return array[0] % max;
}

// ─── Build Character Pool ────────────────────────────────────
/**
 * Builds the full character pool based on currently checked options.
 * Returns an object with the pool string and the count of distinct sets.
 */
function buildCharacterPool() {
  let pool = '';
  let setCount = 0;

  if (optUppercase.checked) { pool += CHAR_SETS.uppercase; setCount++; }
  if (optLowercase.checked) { pool += CHAR_SETS.lowercase; setCount++; }
  if (optNumbers.checked)   { pool += CHAR_SETS.numbers;   setCount++; }
  if (optSymbols.checked)   { pool += CHAR_SETS.symbols;   setCount++; }

  return { pool, setCount };
}

// ─── Generate Password ──────────────────────────────────────
/**
 * Generates a random password of the given length from the
 * provided character pool. Guarantees at least one character
 * from every selected character set for maximum strength.
 */
function generatePassword(length, pool, options) {
  if (!pool || pool.length === 0) return '';

  // Step 1: Guarantee one char from each selected set
  const guaranteed = [];
  if (options.uppercase) guaranteed.push(pickRandom(CHAR_SETS.uppercase));
  if (options.lowercase) guaranteed.push(pickRandom(CHAR_SETS.lowercase));
  if (options.numbers)   guaranteed.push(pickRandom(CHAR_SETS.numbers));
  if (options.symbols)   guaranteed.push(pickRandom(CHAR_SETS.symbols));

  // Step 2: Fill remaining length from full pool
  const remaining = length - guaranteed.length;
  const chars = [...guaranteed];

  for (let i = 0; i < remaining; i++) {
    chars.push(pool[getSecureRandomInt(pool.length)]);
  }

  // Step 3: Shuffle the array (Fisher-Yates)
  for (let i = chars.length - 1; i > 0; i--) {
    const j = getSecureRandomInt(i + 1);
    [chars[i], chars[j]] = [chars[j], chars[i]];
  }

  return chars.join('');
}

/** Pick a random character from a string. */
function pickRandom(str) {
  return str[getSecureRandomInt(str.length)];
}

// ─── Calculate Entropy ───────────────────────────────────────
/**
 * Calculates password entropy in bits.
 * Entropy = length × log₂(poolSize)
 */
function calculateEntropy(length, poolSize) {
  if (poolSize <= 0) return 0;
  return Math.floor(length * Math.log2(poolSize));
}

// ─── Evaluate Strength ──────────────────────────────────────
/**
 * Returns a strength classification based on entropy bits.
 * - Weak:   < 40 bits
 * - Medium: 40–79 bits
 * - Strong: ≥ 80 bits
 */
function evaluateStrength(entropy) {
  if (entropy < 40)  return 'weak';
  if (entropy < 80)  return 'medium';
  return 'strong';
}

// ─── Update Strength UI ─────────────────────────────────────
/**
 * Updates the strength bar, label, and entropy display.
 */
function updateStrengthUI(entropy) {
  const strength = evaluateStrength(entropy);

  // Remove previous strength classes, then add current
  strengthSection.classList.remove('strength-weak', 'strength-medium', 'strength-strong');
  strengthSection.classList.add(`strength-${strength}`);

  // Update label text
  const labels = { weak: '⚠ Weak', medium: '⚡ Medium', strong: '🛡 Strong' };
  strengthLabel.textContent = labels[strength];

  // Update entropy value
  entropyLabel.textContent = `${entropy} bits of entropy`;
}

// ─── Validate At Least One Checkbox ─────────────────────────
/**
 * Ensures at least one character-type checkbox is selected.
 * If none are checked, shows a shake animation and returns false.
 */
function validateOptions() {
  const anyChecked = optUppercase.checked || optLowercase.checked ||
                     optNumbers.checked   || optSymbols.checked;

  if (!anyChecked) {
    checkboxGrid.classList.add('shake');
    // Show toast warning
    showToast('⚠️ Select at least one character type!', true);
    setTimeout(() => checkboxGrid.classList.remove('shake'), 500);
    return false;
  }

  return true;
}

// ─── Main Generate Handler ──────────────────────────────────
/**
 * Orchestrates password generation: validates options,
 * builds pool, generates password, updates UI.
 */
function handleGenerate() {
  if (!validateOptions()) return;

  const length = parseInt(lengthSlider.value, 10);
  const { pool } = buildCharacterPool();

  const options = {
    uppercase: optUppercase.checked,
    lowercase: optLowercase.checked,
    numbers:   optNumbers.checked,
    symbols:   optSymbols.checked
  };

  const password = generatePassword(length, pool, options);

  // Update password field with a little animation
  passwordOutput.classList.add('fade-in');
  passwordOutput.value = password;
  setTimeout(() => passwordOutput.classList.remove('fade-in'), 300);

  // Strength
  const entropy = calculateEntropy(length, pool.length);
  updateStrengthUI(entropy);

  // Button pulse effect
  btnGenerate.classList.add('pulse');
  setTimeout(() => btnGenerate.classList.remove('pulse'), 600);
}

// ─── Copy to Clipboard ──────────────────────────────────────
/**
 * Copies the current password to the clipboard using the
 * modern Clipboard API, with visual feedback.
 */
async function handleCopy() {
  const password = passwordOutput.value;
  if (!password) {
    showToast('⚠️ Generate a password first!', true);
    return;
  }

  try {
    await navigator.clipboard.writeText(password);

    // Swap icons
    copyIcon.classList.add('hidden');
    checkIcon.classList.remove('hidden');
    btnCopy.classList.add('copied');

    showToast('✅ Copied to clipboard!');

    // Revert after 2 seconds
    setTimeout(() => {
      copyIcon.classList.remove('hidden');
      checkIcon.classList.add('hidden');
      btnCopy.classList.remove('copied');
    }, 2000);
  } catch (err) {
    // Fallback for older browsers
    passwordOutput.select();
    document.execCommand('copy');
    showToast('✅ Copied to clipboard!');
  }
}

// ─── Toast Notification ─────────────────────────────────────
let toastTimeout = null;

/**
 * Shows a toast notification at the bottom of the screen.
 * @param {string} message - Text to display.
 * @param {boolean} isWarning - If true, use warning styling.
 */
function showToast(message, isWarning = false) {
  // Clear any existing timeout
  if (toastTimeout) clearTimeout(toastTimeout);

  toastMessage.textContent = message;
  toast.style.background = isWarning
    ? 'linear-gradient(135deg, #f0a500, #e67e22)'
    : '';

  toast.classList.add('show');

  toastTimeout = setTimeout(() => {
    toast.classList.remove('show');
    toast.style.background = '';
  }, 2500);
}

// ─── Theme Toggle ────────────────────────────────────────────
/**
 * Toggles between dark and light mode, saving preference
 * to localStorage.
 */
function toggleTheme() {
  const html = document.documentElement;
  const currentTheme = html.getAttribute('data-theme');
  const newTheme = currentTheme === 'light' ? 'dark' : 'light';

  html.setAttribute('data-theme', newTheme);
  themeIcon.textContent = newTheme === 'light' ? '☀️' : '🌙';

  // Spin animation on icon
  themeIcon.style.transform = 'rotate(360deg)';
  setTimeout(() => { themeIcon.style.transform = 'rotate(0deg)'; }, 350);

  // Persist preference
  localStorage.setItem('securepass-theme', newTheme);
}

/**
 * Loads the saved theme from localStorage on page load.
 */
function loadSavedTheme() {
  const saved = localStorage.getItem('securepass-theme');
  if (saved === 'light') {
    document.documentElement.setAttribute('data-theme', 'light');
    themeIcon.textContent = '☀️';
  }
}

// ─── Slider Label Update ─────────────────────────────────────
/**
 * Updates the displayed password length value beside the slider.
 */
function updateLengthDisplay() {
  lengthValue.textContent = lengthSlider.value;
}

// ─── Event Listeners ─────────────────────────────────────────

// Generate / Regenerate
btnGenerate.addEventListener('click', handleGenerate);
btnRegenerate.addEventListener('click', handleGenerate);

// Copy
btnCopy.addEventListener('click', handleCopy);

// Slider
lengthSlider.addEventListener('input', () => {
  updateLengthDisplay();
  // Auto-regenerate on slider change if a password exists
  if (passwordOutput.value) handleGenerate();
});

// Checkboxes — auto-regenerate when toggled (if password exists)
[optUppercase, optLowercase, optNumbers, optSymbols].forEach(cb => {
  cb.addEventListener('change', () => {
    if (passwordOutput.value) handleGenerate();
  });
});

// Theme
themeToggle.addEventListener('click', toggleTheme);

// Keyboard accessibility: Enter to generate, Ctrl+C handled by browser
document.addEventListener('keydown', (e) => {
  if (e.key === 'Enter') handleGenerate();
});

// ─── Initialisation ──────────────────────────────────────────
/**
 * Runs on page load: restore theme, set slider label,
 * and auto-generate a password.
 */
function init() {
  loadSavedTheme();
  updateLengthDisplay();
  handleGenerate(); // Generate a password on page load
}

// Run init when DOM is ready
document.addEventListener('DOMContentLoaded', init);
