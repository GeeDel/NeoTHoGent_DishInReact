import React, { useEffect } from 'react';
import { userManager } from './oidcConfig';
// co-pilot
export default function Callback() {
  useEffect(() => {
    userManager.signinRedirectCallback().then(() => {
      window.location.href = '/';
    });
  }, []);

  return <div>Bezig met inloggen...</div>;
}
