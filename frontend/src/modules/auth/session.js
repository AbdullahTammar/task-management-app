const KEY = 'tm.session';

export const credentials = {
  username: 'admin',
  password: '123456'
};

export function getSession() {
  try {
    const raw = localStorage.getItem(KEY);
    return raw ? JSON.parse(raw) : null;
  } catch {
    return null;
  }
}

export function isAuthenticated() {
  return !!getSession();
}

export function signIn(username, password) {
  if (username === credentials.username && password === credentials.password) {
    const session = { username, signedInAt: new Date().toISOString() };
    localStorage.setItem(KEY, JSON.stringify(session));
    return session;
  }
  return null;
}

export function clearSession() {
  localStorage.removeItem(KEY);
}
