import React, { useEffect } from "react";
import { completeLogin } from "../auth/authService";
import { useNavigate } from "react-router-dom";

const CallbackPage = () => {
  const navigate = useNavigate();

  useEffect(() => {
    completeLogin()
      .then(user => {
        console.log("Ingelogd als:", user.profile);
        navigate("/"); // navigeer terug naar home of dashboard
      })
      .catch(error => {
        console.error("Fout bij login callback", error);
      });
  }, [navigate]);

  return <p>Aanmelden wordt afgehandeld...</p>;
};

export default CallbackPage;
