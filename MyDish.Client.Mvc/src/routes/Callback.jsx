import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { completeLogin } from "../auth/authService";

const Callback = () => {
  const navigate = useNavigate();

  useEffect(() => {
    completeLogin().then(() => navigate("/"));
  }, [navigate]);

  return <p>Even geduld...</p>;
};

export default Callback;