import { useAuth } from "./AuthContext";
import { Navigate } from "react-router-dom";

const RequireAuth = ({ children }) => {
  const { isAuthenticated } = useAuth();
  return isAuthenticated ? children : <Navigate to="/" />;
};

export default RequireAuth;