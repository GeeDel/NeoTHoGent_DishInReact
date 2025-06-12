import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { signinRedirectCallback } from "../auth/authService";

const Callback = () => {
  const navigate = useNavigate();

  useEffect(() => {
    signinRedirectCallback().then(() => navigate("/"));
  }, []);

  return <p>Even geduld...</p>;
};

export default Callback;