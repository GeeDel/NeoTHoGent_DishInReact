import React, { useEffect } from "react";
import { login } from "../auth/authService";

const LoginPage = () => {
  useEffect(() => {
    login(); //IdentityServer
  }, []);

  return (
    <div>
      <p>Je wordt doorgestuurd naar de loginpagina...</p>
    </div>
  );
};

export default LoginPage;
