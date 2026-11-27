import client from './client';

// POST /api/kyc/upload — sent as a form (multipart), because it contains a file.
export async function uploadKyc(documentType, file) {
  const form = new FormData();
  form.append('documentType', documentType);
  form.append('file', file);
  const response = await client.post('/api/kyc/upload', form);
  return response.data;
}

// GET /api/kyc/my — the customer's own documents.
export async function getMyKyc() {
  const response = await client.get('/api/kyc/my');
  return response.data;
}

// GET /api/kyc?status=... — admin; status is optional.
export async function getAllKyc(status) {
  const response = await client.get('/api/kyc', { params: { status } });
  return response.data;
}

// Opens the file in a new tab using a 5-minute link from the API.
// The tab is opened straight away (browsers block tabs opened after waiting for a
// server reply), then the file is loaded into it once the link arrives.
export async function openKycFile(id) {
  const tab = window.open('', '_blank');
  try {
    const response = await client.get(`/api/kyc/${id}/view`);
    if (tab) {
      tab.opener = null; // the file's page can't control our app
      tab.location.href = response.data.url;
    }
  } catch (err) {
    tab?.close();
    throw err;
  }
}

// PUT /api/kyc/{id}/status — admin: Verified or Rejected.
export async function updateKycStatus(id, status, remarks) {
  const response = await client.put(`/api/kyc/${id}/status`, { status, remarks });
  return response.data;
}
