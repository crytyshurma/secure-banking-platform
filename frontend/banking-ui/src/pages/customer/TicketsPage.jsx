import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { getErrorMessage } from '../../api/client';
import { createTicket, getTickets } from '../../api/ticketApi';
import Modal from '../../components/Modal';
import { formatDate, formatDateTime } from '../../utils/format';

// Design: docs/ui/10-customer-tickets.png and 10b-customer-new-ticket.png
export default function TicketsPage() {
  const navigate = useNavigate();
  const [tickets, setTickets] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [showForm, setShowForm] = useState(false);

  useEffect(() => {
    getTickets()
      .then(setTickets)
      .catch((err) => setError(getErrorMessage(err)))
      .finally(() => setLoading(false));
  }, []);

  return (
    <>
      <div className="page-header">
        <h1 className="page-title">My Support Tickets</h1>
        <button className="btn btn-primary" onClick={() => setShowForm(true)}>New ticket</button>
      </div>

      {error && <div className="banner banner-error">{error}</div>}

      <div className="card table-card">
        <table className="table">
          <thead>
            <tr>
              <th>Ticket no.</th>
              <th>Subject</th>
              <th>Created on</th>
              <th>Last reply</th>
            </tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={4} className="muted">Loading…</td></tr>}
            {!loading && tickets.length === 0 && (
              <tr><td colSpan={4} className="muted">No tickets yet. Click &ldquo;New ticket&rdquo; if you need help.</td></tr>
            )}
            {tickets.map((t) => (
              <tr key={t.id} className="clickable" onClick={() => navigate(`/tickets/${t.id}`)}>
                <td><strong>{t.referenceNo}</strong></td>
                <td className="wrap">{t.subject}</td>
                <td>{formatDate(t.createdAt)}</td>
                <td>{formatDateTime(t.lastMessageAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {showForm && (
        <NewTicketModal onClose={() => setShowForm(false)}
                        onCreated={(ticket) => navigate(`/tickets/${ticket.id}`)} />
      )}
    </>
  );
}

// The "New ticket" dialog.
function NewTicketModal({ onClose, onCreated }) {
  const [subject, setSubject] = useState('');
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');
  const [saving, setSaving] = useState(false);

  async function handleSubmit(e) {
    e.preventDefault();
    setError('');
    setSaving(true);
    try {
      onCreated(await createTicket(subject, message));
    } catch (err) {
      setError(getErrorMessage(err));
      setSaving(false);
    }
  }

  return (
    <Modal
      title="New ticket"
      onClose={onClose}
      footer={
        <>
          <button className="btn btn-secondary" onClick={onClose}>Cancel</button>
          <button className="btn btn-primary" type="submit" form="new-ticket-form" disabled={saving}>
            {saving ? 'Submitting…' : 'Submit'}
          </button>
        </>
      }
    >
      <form id="new-ticket-form" onSubmit={handleSubmit}>
        {error && <div className="banner banner-error">{error}</div>}

        <div className="form-field">
          <label className="form-label" htmlFor="subject">Subject</label>
          <input id="subject" className="input" required maxLength={200}
                 value={subject} onChange={(e) => setSubject(e.target.value)} />
        </div>
        <div className="form-field" style={{ marginBottom: 0 }}>
          <label className="form-label" htmlFor="message">Message</label>
          <textarea id="message" className="input" rows={4} required maxLength={4000}
                    value={message} onChange={(e) => setMessage(e.target.value)} />
        </div>
      </form>
    </Modal>
  );
}
