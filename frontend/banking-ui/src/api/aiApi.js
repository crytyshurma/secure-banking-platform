import client from './client';

// POST /api/ai/tickets/{id}/{feature} — agents only.
// feature: 'summary' | 'sentiment' | 'suggest-reply' | 'next-actions'
export async function askAi(ticketId, feature) {
  const response = await client.post(`/api/ai/tickets/${ticketId}/${feature}`);
  return response.data;
}
