import client from './client';

// GET /api/profile — the logged-in customer's profile.
export async function getProfile() {
  const response = await client.get('/api/profile');
  return response.data;
}

// POST /api/profile — create or update. profile = { fullName, phone, dateOfBirth, address }.
export async function saveProfile(profile) {
  const response = await client.post('/api/profile', profile);
  return response.data;
}
