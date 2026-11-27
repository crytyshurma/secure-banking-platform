import { useEffect, useState } from 'react';
import { createAgent, getAgents } from '../../api/adminApi';
import { getErrorMessage } from '../../api/client';
import Modal from '../../components/Modal';
import { formatDate } from '../../utils/format';

const EMPTY_FORM = { fullName: '', email: '', temporaryPassword: '' };

// Design: docs/ui/17-admin-agents.png and 17b-admin-create-agent.png
export default function AgentsPage() {
  const [agents, setAgents] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [showForm, setShowForm] = useState(false);

  async function loadAgents() {
    try {
      setAgents(await getAgents());
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadAgents();
  }, []);

  async function handleCreated(agent) {
    setShowForm(false);
    setSuccess(`Agent ${agent.email} created.`);
    await loadAgents();
  }

  return (
    <>
      <div className="page-header">
        <h1 className="page-title">Agents</h1>
        <button className="btn btn-primary" onClick={() => setShowForm(true)}>Create agent</button>
      </div>

      {error && <div className="banner banner-error">{error}</div>}
      {success && <div className="banner banner-success">{success}</div>}

      <div className="card table-card">
        <table className="table">
          <thead>
            <tr>
              <th>Full name</th>
              <th>Email</th>
              <th>Created on</th>
            </tr>
          </thead>
          <tbody>
            {loading && (
              <tr><td colSpan={3} className="muted">Loading…</td></tr>
            )}
            {!loading && agents.length === 0 && (
              <tr><td colSpan={3} className="muted">No agents yet. Create the first one.</td></tr>
            )}
            {agents.map((agent) => (
              <tr key={agent.id}>
                <td>{agent.fullName ?? '—'}</td>
                <td>{agent.email}</td>
                <td>{formatDate(agent.createdAt)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {showForm && <CreateAgentModal onClose={() => setShowForm(false)} onCreated={handleCreated} />}
    </>
  );
}

// The "Create agent" dialog.
function CreateAgentModal({ onClose, onCreated }) {
  const [form, setForm] = useState(EMPTY_FORM);
  const [error, setError] = useState('');
  const [saving, setSaving] = useState(false);

  function handleChange(e) {
    setForm({ ...form, [e.target.name]: e.target.value });
  }

  async function handleSubmit(e) {
    e.preventDefault();
    setError('');
    setSaving(true);
    try {
      onCreated(await createAgent(form));
    } catch (err) {
      setError(getErrorMessage(err));
      setSaving(false);
    }
  }

  return (
    <Modal
      title="Create agent"
      onClose={onClose}
      footer={
        <>
          <button className="btn btn-secondary" onClick={onClose}>Cancel</button>
          <button className="btn btn-primary" type="submit" form="create-agent-form" disabled={saving}>
            {saving ? 'Creating…' : 'Create'}
          </button>
        </>
      }
    >
      <form id="create-agent-form" onSubmit={handleSubmit}>
        {error && <div className="banner banner-error">{error}</div>}

        <div className="form-field">
          <label className="form-label" htmlFor="fullName">Full name</label>
          <input id="fullName" name="fullName" className="input" required maxLength={100}
                 value={form.fullName} onChange={handleChange} />
        </div>
        <div className="form-field">
          <label className="form-label" htmlFor="agentEmail">Email</label>
          <input id="agentEmail" name="email" type="email" className="input" required
                 value={form.email} onChange={handleChange} />
        </div>
        <div className="form-field" style={{ marginBottom: 0 }}>
          <label className="form-label" htmlFor="temporaryPassword">Temporary password</label>
          <input id="temporaryPassword" name="temporaryPassword" className="input" required
                 value={form.temporaryPassword} onChange={handleChange} />
          <div className="hint">Share this securely. Minimum 8 characters, a letter and a number.</div>
        </div>
      </form>
    </Modal>
  );
}
