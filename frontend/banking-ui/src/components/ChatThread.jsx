import { formatDateTime } from '../utils/format';

// The conversation on a ticket with a reply box, used by both customers and agents.
// Messages from the viewer's side (viewerRole) appear on the right.
export default function ChatThread({ ticket, viewerRole, viewerId, reply, onReplyChange, onSend, sending, hint }) {
  function senderLabel(m) {
    if (m.senderUserId === viewerId) return 'You';
    return m.senderRole === 'Agent' ? `${m.senderName} · SecureBank Support` : m.senderName;
  }

  function handleSubmit(e) {
    e.preventDefault();
    if (reply.trim()) onSend();
  }

  return (
    <div className="card table-card">
      <div className="chat">
        {ticket.messages.map((m) => (
          <div key={m.id} className={`chat-message ${m.senderRole === viewerRole ? 'mine' : ''}`}>
            <div className="hint">{senderLabel(m)} · {formatDateTime(m.createdAt)}</div>
            <div className="chat-bubble">{m.message}</div>
          </div>
        ))}
      </div>

      <form className="chat-reply" onSubmit={handleSubmit}>
        <textarea className="input" rows={4} maxLength={4000} placeholder="Write a reply…" aria-label="Reply"
                  value={reply} onChange={(e) => onReplyChange(e.target.value)} />
        <div className="chat-reply-footer">
          <span className="hint">{hint}</span>
          <button type="submit" className="btn btn-primary" disabled={sending || !reply.trim()}>
            {sending ? 'Sending…' : 'Send'}
          </button>
        </div>
      </form>
    </div>
  );
}
