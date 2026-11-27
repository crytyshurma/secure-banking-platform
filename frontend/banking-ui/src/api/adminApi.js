import client from './client';

// GET /api/admin/users?role=Agent
export async function getUsers(role) {
  const response = await client.get('/api/admin/users', { params: { role } });
  return response.data;
}

// POST /api/admin/agents — agent = { fullName, email, temporaryPassword }.
export async function createAgent(agent) {
  const response = await client.post('/api/admin/agents', agent);
  return response.data;
}

// PUT /api/admin/users/{id}/active
export async function setUserActive(id, isActive) {
  const response = await client.put(`/api/admin/users/${id}/active`, { isActive });
  return response.data;
}
