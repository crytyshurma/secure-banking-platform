import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { getMyApplications } from '../../api/applicationApi';
import { useAuth } from '../../auth/AuthContext';

const STATUSES = [
  { key: 'Submitted', label: 'Submitted', colour: '#9ca3af' },
  { key: 'UnderReview', label: 'Under Review', colour: '#3b82f6' },
  { key: 'Approved', label: 'Approved', colour: '#16a34a' },
  { key: 'Rejected', label: 'Rejected', colour: '#dc2626' },
];

// Design: docs/ui/03-customer-dashboard.png
// The KYC prompt (Phase 4) and latest notifications (Phase 5) are added later.
export default function DashboardPage() {
  const { user } = useAuth();
  const [applications, setApplications] = useState([]);

  useEffect(() => {
    getMyApplications().then(setApplications).catch(() => setApplications([]));
  }, []);

  // Count applications per status, e.g. { Approved: 2, Rejected: 1 }.
  const counts = {};
  applications.forEach((a) => {
    counts[a.status] = (counts[a.status] ?? 0) + 1;
  });

  return (
    <>
      <h1 className="page-title">Dashboard</h1>
      {/* Show the email until the customer has saved their name. */}
      <p className="muted" style={{ marginTop: 0, marginBottom: 24 }}>Welcome back, {user.fullName ?? user.email}.</p>

      {!user.fullName && (
        <div className="banner banner-info banner-with-action">
          <div>
            <strong>Complete your profile</strong>
            <div>Add your name, phone, date of birth and address before applying for products.</div>
          </div>
          <Link to="/profile" className="btn btn-sm btn-primary link-button">Complete profile</Link>
        </div>
      )}

      <div className="stat-grid">
        {STATUSES.map((s) => (
          <div key={s.key} className="card stat-card">
            <div className="stat-label">
              <span className="muted">{s.label}</span>
              <span className="dot" style={{ background: s.colour }} />
            </div>
            <div className="stat-value">{counts[s.key] ?? 0}</div>
          </div>
        ))}
      </div>
    </>
  );
}
