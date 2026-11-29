import client from './client';

// GET /api/tickets — customer: own tickets; agent: all tickets.
export async function getTickets() {
  const response = await client.get('/api/tickets');
  return response.data;
}

// POST /api/tickets — a customer raises a ticket.
export async function createTicket(subject, message) {
  const response = await client.post('/api/tickets', { subject, message });
  return response.data;
}

// GET /api/tickets/{id} — the ticket with its messages.
export async function getTicket(id) {
  const response = await client.get(`/api/tickets/${id}`);
  return response.data;
}

// POST /api/tickets/{id}/messages — returns the updated ticket.
export async function addTicketMessage(id, message) {
  const response = await client.post(`/api/tickets/${id}/messages`, { message });
  return response.data;
}
