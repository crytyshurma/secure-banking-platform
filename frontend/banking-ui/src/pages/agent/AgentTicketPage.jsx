import { Link, useParams } from 'react-router-dom';
import { useAuth } from '../../auth/AuthContext';
import AiPanel from '../../components/AiPanel';
import ChatThread from '../../components/ChatThread';
import useTicket from '../../hooks/useTicket';

// Design: docs/ui/13-agent-ticket-detail-ai.png — chat on the left, AI assistant on the right.
export default function AgentTicketPage() {
  const { id } = useParams();
  const { user } = useAuth();
  const { ticket, reply, setReply, send, sending, error } = useTicket(id);

  if (!ticket) {
    return error ? <div className="banner banner-error">{error}</div> : <p className="muted">Loading…</p>;
  }

  return (
    <>
      <Link to="/agent/tickets">← Back to queue</Link>

      <div className="card" style={{ marginTop: 8 }}>
        <h1 className="page-title">{ticket.subject}</h1>
        <div className="muted">
          {ticket.referenceNo} · {ticket.customerName ?? 'Customer'} · {ticket.customerEmail}
        </div>
      </div>

      {error && <div className="banner banner-error">{error}</div>}

      <div className="ticket-columns">
        <ChatThread ticket={ticket} viewerRole="Agent" viewerId={user.userId}
                    reply={reply} onReplyChange={setReply} onSend={send} sending={sending}
                    hint="Replies appear in the customer's ticket." />
        {/* "Use this reply" copies the suggestion into the reply box so the agent can edit it */}
        <AiPanel ticketId={ticket.id} onUseReply={setReply} />
      </div>
    </>
  );
}
