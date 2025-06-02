
// co-pilot
// frontend/src/api/token.js
export async function getAccessToken() {
  const response = await fetch('https://localhost:5001/connect/token');
  if (!response.ok) throw new Error('Token ophalen mislukt');
  const data = await response.json();
  return data.access_token;
}
