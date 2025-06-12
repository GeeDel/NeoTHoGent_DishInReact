import { createContext, useContext, useEffect, useState } from "react";
import { getUser, login as loginUser, logout as logoutUser, signinSilent } from "./authService"

const AuthContext = createContext();

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);

  useEffect(() => {
    getUser().then(user => {
      if (user && !user.expired) setUser(user);
    });

    const interval = setInterval(() => {
      signinSilent().then(setUser).catch(console.error);
    }, 60000); // elke minuut verversen

    return () => clearInterval(interval);
  }, []);

  const handleLogin = () => loginUser();
  const handleLogout = () => logoutUser();

  return (
    <AuthContext.Provider value={{ user, isAuthenticated: !!user, login: handleLogin,
    logout: handleLogout }}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => useContext(AuthContext);