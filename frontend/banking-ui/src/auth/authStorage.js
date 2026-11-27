// Keeps the logged-in user (token, role, email, name) in sessionStorage,
// so a page refresh doesn't log you out, but closing the browser tab does.
const KEY = 'securebank.auth';

export function loadAuth() {
  try {
    const saved = JSON.parse(sessionStorage.getItem(KEY));
    // Ignore a saved login whose token has already expired.
    if (saved && new Date(saved.expiresAt) > new Date()) {
      return saved;
    }
  } catch {
    // Nothing saved, or storage is blocked — treat as logged out.
  }
  return null;
}

export function saveAuth(auth) {
  sessionStorage.setItem(KEY, JSON.stringify(auth));
}

export function clearAuth() {
  sessionStorage.removeItem(KEY);
}

// The first page each role sees after logging in.
export function homePathFor(role) {
  if (role === 'Admin') return '/admin/applications';
  if (role === 'Agent') return '/agent/tickets';
  return '/dashboard';
}
