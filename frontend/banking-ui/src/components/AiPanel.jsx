import { useState } from 'react';
import { askAi } from '../api/aiApi';
import { getErrorMessage } from '../api/client';
import StatusBadge from './StatusBadge';

const FEATURES = [
  { key: 'summary', button: 'Summarize', title: 'Summary' },
  { key: 'sentiment', button: 'Sentiment', title: 'Sentiment' },
  { key: 'suggest-reply', button: 'Suggest reply', title: 'Suggested reply' },
  { key: 'next-actions', button: 'Next actions', title: 'Next best actions' },
];

// The AI assistant beside the ticket (design: docs/ui/13-agent-ticket-detail-ai.png).
// Each button asks for one thing; nothing is sent to the customer from here.
export default function AiPanel({ ticketId, onUseReply }) {
  const [results, setResults] = useState({}); // e.g. { summary: {...}, sentiment: {...} }
  const [loading, setLoading] = useState({});
  const [errors, setErrors] = useState({});

  async function run(key) {
    setLoading((l) => ({ ...l, [key]: true }));
    setErrors((e) => ({ ...e, [key]: '' }));
    try {
      const data = await askAi(ticketId, key);
      setResults((r) => ({ ...r, [key]: data }));
    } catch (err) {
      setErrors((e) => ({ ...e, [key]: getErrorMessage(err) }));
    } finally {
      setLoading((l) => ({ ...l, [key]: false }));
    }
  }

  function renderResult(key, data) {
    if (key === 'summary') return <p className="ai-text">{data.summary}</p>;

    if (key === 'sentiment') {
      return (
        <div className="row-actions">
          <StatusBadge status={data.sentiment} />
          <span>{data.reason}</span>
        </div>
      );
    }

    if (key === 'suggest-reply') {
      return (
        <>
          <div className="ai-reply">{data.reply}</div>
          <button className="btn btn-sm btn-primary" onClick={() => onUseReply(data.reply)}>Use this reply</button>
        </>
      );
    }

    return (
      <ol className="ai-actions">
        {data.actions.map((action) => <li key={action}>{action}</li>)}
      </ol>
    );
  }

  return (
    <div className="card table-card">
      <div className="ai-header">
        <h2 className="section-title">AI Assistant</h2>
        <div className="ai-buttons">
          {FEATURES.map((f) => (
            <button key={f.key} className="btn btn-sm btn-secondary" disabled={loading[f.key]} onClick={() => run(f.key)}>
              {f.button}
            </button>
          ))}
        </div>
      </div>

      {/* A section appears once its button has been clicked */}
      {FEATURES.filter((f) => loading[f.key] || errors[f.key] || results[f.key]).map((f) => (
        <div key={f.key} className="ai-section">
          <div className="category">{f.title}</div>
          {loading[f.key] && <p className="muted">Generating…</p>}
          {!loading[f.key] && errors[f.key] && <div className="error-text">{errors[f.key]}</div>}
          {!loading[f.key] && !errors[f.key] && results[f.key] && renderResult(f.key, results[f.key])}
        </div>
      ))}

      <div className="ai-section hint">AI suggestions — always review before sending.</div>
    </div>
  );
}
