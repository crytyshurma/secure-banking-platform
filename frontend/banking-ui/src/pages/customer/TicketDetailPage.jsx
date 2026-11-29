import { Link, useParams } from 'react-router-dom';
import { useAuth } from '../../auth/AuthContext';
import ChatThread from '../../components/ChatThread';
import useTicket from '../../hooks/useTicket';
import { formatDate } from '../../utils/format';

// Design: docs/ui/11-customer-ticket-detail.png (no AI features for customers).
export default function TicketDetailPage() {
  const { id } = useParams();
  const { user } = useAuth();
  const { ticket, reply, setReply, send, sending, error } = useTicket(id);

  if (!ticket) {
    return error ? <div className="banner banner-error">{error}</div> : <p className="muted">Loading…</p>;
  }

  return (
    <div style={{ maxWidth: 680 }}>
      <Link to="/tickets">← Back to tickets</Link>
      <h1 className="page-title" style={{ marginTop: 8 }}>{ticket.subject}</h1>
      <p className="muted" style={{ marginTop: 0, marginBottom: 24 }}>
        {ticket.referenceNo} · Created {formatDate(ticket.createdAt)}
      </p>

      {error && <div className="banner banner-error">{error}</div>}

      <ChatThread ticket={ticket} viewerRole="Customer" viewerId={user.userId}
                  reply={reply} onReplyChange={setReply} onSend={send} sending={sending} />
    </div>
  );
}
