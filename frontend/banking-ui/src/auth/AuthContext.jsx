import { createContext, useContext, useState } from 'react';
import { loadAuth, saveAuth, clearAuth } from './authStorage';

// Makes the logged-in user available to every component:
//   const { user, login, logout } = useAuth();
// user is null when nobody is logged in, otherwise { token, role, email, fullName, ... }.
const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(loadAuth);

  function login(loginResponse) {
    saveAuth(loginResponse);
    setUser(loginResponse);
  }

  function logout() {
    clearAuth();
    setUser(null);
  }

  // Used after saving the profile, so the navbar and dashboard show the new name.
  function updateUser(changes) {
    const updated = { ...user, ...changes };
    saveAuth(updated);
    setUser(updated);
  }

  return (
    <AuthContext.Provider value={{ user, login, logout, updateUser }}>
      {children}
    </AuthContext.Provider>
  );
}

// eslint-disable-next-line react-refresh/only-export-components
export function useAuth() {
  return useContext(AuthContext);
}
