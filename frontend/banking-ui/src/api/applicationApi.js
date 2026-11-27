import client from './client';

// GET /api/products
export async function getProducts() {
  const response = await client.get('/api/products');
  return response.data;
}

// POST /api/applications — amount is null for a savings account.
export async function createApplication(productId, amount) {
  const response = await client.post('/api/applications', { productId, amount });
  return response.data;
}

// GET /api/applications/my — the customer's own applications.
export async function getMyApplications() {
  const response = await client.get('/api/applications/my');
  return response.data;
}

// GET /api/applications?status=... — admin; status is optional.
export async function getAllApplications(status) {
  const response = await client.get('/api/applications', { params: { status } });
  return response.data;
}

// GET /api/applications/{id}
export async function getApplication(id) {
  const response = await client.get(`/api/applications/${id}`);
  return response.data;
}

// PUT /api/applications/{id}/status — admin: UnderReview, Approved or Rejected.
export async function updateApplicationStatus(id, status, remarks) {
  const response = await client.put(`/api/applications/${id}/status`, { status, remarks });
  return response.data;
}
