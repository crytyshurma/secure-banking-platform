import { useEffect, useState } from 'react';
import { getHealth } from '../api/healthApi';
import StatusBadge from '../components/StatusBadge';

// Temporary start page for Phase 1: confirms the React app can reach the API.
// It will be replaced by the Login page in Phase 2.
export default function HomePage() {
  const [apiStatus, setApiStatus] = useState('checking'); // checking | ok | down

  useEffect(() => {
    getHealth()
      .then(() => setApiStatus('ok'))
      .catch(() => setApiStatus('down'));
  }, []);

  return (
    <div className="page">
      <h1 className="page-title" style={{ color: 'var(--color-primary)' }}>SecureBank</h1>
      <p className="muted">Phase 1 setup — the project skeleton is running.</p>

      <div className="card">
        <h2 className="section-title">API connection</h2>
        {apiStatus === 'checking' && <div className="banner banner-info">Checking the API…</div>}
        {apiStatus === 'ok' && <div className="banner banner-success">Connected to the API.</div>}
        {apiStatus === 'down' && (
          <div className="banner banner-error">
            Cannot reach the API. Start it with <code>dotnet run --project backend/BankingApp.Api</code>.
          </div>
        )}
      </div>

      <div className="card">
        <h2 className="section-title">Shared styles</h2>
        <p style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
          <StatusBadge status="Submitted" />
          <StatusBadge status="UnderReview" />
          <StatusBadge status="Approved" />
          <StatusBadge status="Rejected" />
          <StatusBadge status="Pending" />
        </p>
        <p style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
          <button className="btn btn-primary">Primary</button>
          <button className="btn btn-secondary">Secondary</button>
          <button className="btn btn-danger">Danger</button>
          <button className="btn btn-success">Approve</button>
        </p>
      </div>
    </div>
  );
}
