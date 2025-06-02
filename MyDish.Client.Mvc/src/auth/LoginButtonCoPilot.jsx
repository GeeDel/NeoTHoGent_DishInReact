import React from "react";
// co-pilot
import { userManager } from './oidcConfigCoPilot';

export default function LoginButton() {
  const login = () => {
    userManager.signinRedirect();
  };

  return <button onClick={login}>Inloggen</button>;
}
