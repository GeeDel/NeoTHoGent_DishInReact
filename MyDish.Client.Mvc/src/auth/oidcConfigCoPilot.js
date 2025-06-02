import { UserManager } from 'oidc-client-ts';
// co-pilot
const oidcConfig = {
  authority: 'https://localhost:5001', // jouw IdentityServer
  client_id: 'react-frontend',
  redirect_uri: 'http://localhost:5173/callback',
  post_logout_redirect_uri: 'http://localhost:5173',
  response_type: 'code',
  scope: 'openid profile voedselvoorraadbeheer.api',
};

export const userManager = new UserManager(oidcConfig);
