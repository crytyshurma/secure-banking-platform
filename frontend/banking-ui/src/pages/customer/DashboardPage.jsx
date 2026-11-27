import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { getMyApplications } from '../../api/applicationApi';
import { getMyKyc } from '../../api/kycApi';
import { getNotifications } from '../../api/notificationApi';
import { useAuth } from '../../auth/AuthContext';
import { formatDateTime } from '../../utils/format';

const STATUSES = [
  { key: 'Submitted', label: 'Submitted', colour: '#9ca3af' },
  { key: 'UnderReview', label: 'Under Review', colour: '#3b82f6' },
  { key: 'Approved', label: 'Approved', colour: '#16a34a' },
  { key: 'Rejected', label: 'Rejected', colour: '#dc2626' },
];

// Design: docs/ui/03-customer-dashboard.png
export default function DashboardPage() {
  const { user } = useAuth();
  const [applications, setApplications] = useState([]);
  const [hasKyc, setHasKyc] = useState(true); // assume yes until we know, so the banner doesn't flash
  const [notifications, setNotifications] = useState([]);

  useEffect(() => {
    getMyApplications().then(setApplications).catch(() => setApplications([]));
    getMyKyc().then((docs) => setHasKyc(docs.length > 0)).catch(() => {});
    getNotifications().then((list) => setNotifications(list.slice(0, 3))).catch(() => {});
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

      {!hasKyc && (
        <div className="banner banner-info banner-with-action">
          <div>
            <strong>Upload KYC documents</strong>
            <div>We need proof of identity and address to review your applications.</div>
          </div>
          <Link to="/kyc" className="btn btn-sm btn-primary link-button">Upload documents</Link>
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

      <div className="card table-card" style={{ marginTop: 24 }}>
        <div className="card-header">
          <h2 className="section-title" style={{ margin: 0 }}>Latest notifications</h2>
          <Link to="/notifications">View all</Link>
        </div>
        {notifications.length === 0 && <p className="muted" style={{ padding: '0 24px 8px' }}>No notifications yet.</p>}
        {notifications.map((n) => (
          <div key={n.id} className={`notification ${n.isRead ? '' : 'unread'}`}>
            <span>{n.message}</span>
            <span className="hint">{formatDateTime(n.createdAt)}</span>
          </div>
        ))}
      </div>
    </>
  );
}
