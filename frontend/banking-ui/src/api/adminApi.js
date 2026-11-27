import client from './client';

// GET /api/admin/agents
export async function getAgents() {
  const response = await client.get('/api/admin/agents');
  return response.data;
}

// POST /api/admin/agents — agent = { fullName, email, temporaryPassword }.
export async function createAgent(agent) {
  const response = await client.post('/api/admin/agents', agent);
  return response.data;
}
