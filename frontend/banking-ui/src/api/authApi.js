import client from './client';

// POST /api/auth/register — creates a customer account; returns the same data as login.
export async function register(email, password) {
  const response = await client.post('/api/auth/register', { email, password });
  return response.data;
}

// POST /api/auth/login — returns { token, expiresAt, userId, email, role, fullName }.
export async function login(email, password) {
  const response = await client.post('/api/auth/login', { email, password });
  return response.data;
}
