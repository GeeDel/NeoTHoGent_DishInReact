// deepseek
export const identityConfig = {
  authority: import.meta.env.VITE_IDENTITY_SERVER_URL,
  client_id: import.meta.env.VITE_CLIENT_ID,
  client_secret: import.meta.env.VITE_CLIENT_SECRET,
  scope: 'voedselvoorraadbeheer.api',
  grant_type: 'client_credentials'
};