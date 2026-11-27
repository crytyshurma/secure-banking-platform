import client from './client';

// GET /api/health — checks that the API is running.
export async function getHealth() {
  const response = await client.get('/api/health');
  return response.data;
}
