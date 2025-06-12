import { UserManager, WebStorageStateStore } from "oidc-client-ts";

const oidcConfig = {
  authority: "https://localhost:5001",
  client_id: "react-client",
  redirect_uri: "http://localhost:5173/callback",
  post_logout_redirect_uri: "http://localhost:5173",
  response_type: "code",
  scope: "openid profile voedselvoorraadbeheer.api offline_access",
  userStore: new WebStorageStateStore({ store: window.localStorage }),
  automaticSilentRenew: true, // probeer automatisch te verlengen
  silent_redirect_uri: "http://localhost:5173/silent-renew.html", 
  filterProtocolClaims: true,
  loadUserInfo: true,
};

export const userManager = new UserManager(oidcConfig);

export function login() {
  return userManager.signinRedirect();
}

export function logout() {
  return userManager.signoutRedirect();
}

export function completeLogin() {
  return userManager.signinRedirectCallback();
}

export function getUser() {
  return userManager.getUser();
}

export function signinSilent() {
  return userManager.signinSilent();
}
