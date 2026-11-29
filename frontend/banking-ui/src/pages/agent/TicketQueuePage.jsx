import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { getErrorMessage } from '../../api/client';
import { getTickets } from '../../api/ticketApi';
import { formatDate, formatDateTime } from '../../utils/format';

// Design: docs/ui/12-agent-ticket-queue.png — clicking a row opens the ticket.
export default function TicketQueuePage() {
  const navigate = useNavigate();
  const [tickets, setTickets] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    getTickets()
      .then(setTickets)
      .catch((err) => setError(getErrorMessage(err)))
      .finally(() => setLoading(false));
  }, []);

  return (
    <>
      <h1 className="page-title" style={{ marginBottom: 24 }}>Ticket Queue</h1>

      {error && <div className="banner banner-error">{error}</div>}

      <div className="card table-card">
        <table className="table">
          <thead>
            <tr>
              <th>Ticket no.</th>
              <th>Customer name</th>
              <th>Subject</th>
              <th>Created on</th>
              <th>Last message</th>
            </tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={5} className="muted">Loading…</td></tr>}
            {!loading && tickets.length === 0 && (
              <tr><td colSpan={5} className="muted">No tickets yet.</td></tr>
            )}
            {tickets.map((t) => (
              <tr key={t.id} className="clickable" onClick={() => navigate(`/agent/tickets/${t.id}`)}>
                <td><strong>{t.referenceNo}</strong></td>
                <td>{t.customerName ?? t.customerEmail}</td>
                <td className="wrap">{t.subject}</td>
                <td>{formatDate(t.createdAt)}</td>
                <td>{formatDateTime(t.lastMessageAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}
