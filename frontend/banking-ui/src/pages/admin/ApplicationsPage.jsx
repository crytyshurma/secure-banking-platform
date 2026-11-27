import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { getAllApplications } from '../../api/applicationApi';
import { getErrorMessage } from '../../api/client';
import StatusBadge from '../../components/StatusBadge';
import { formatAmount, formatDate } from '../../utils/format';

// Tabs: value '' means all statuses.
const TABS = [
  { value: '', label: 'All' },
  { value: 'Submitted', label: 'Submitted' },
  { value: 'UnderReview', label: 'Under Review' },
  { value: 'Approved', label: 'Approved' },
  { value: 'Rejected', label: 'Rejected' },
];

// Design: docs/ui/14-admin-applications.png — clicking a row opens the detail page.
export default function ApplicationsPage() {
  const navigate = useNavigate();
  const [status, setStatus] = useState('');
  const [applications, setApplications] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Reload whenever the selected tab changes.
  useEffect(() => {
    setLoading(true);
    getAllApplications(status || undefined)
      .then(setApplications)
      .catch((err) => setError(getErrorMessage(err)))
      .finally(() => setLoading(false));
  }, [status]);

  return (
    <>
      <h1 className="page-title" style={{ marginBottom: 24 }}>Applications</h1>

      <div className="tabs">
        {TABS.map((tab) => (
          <button key={tab.value} className={`tab ${status === tab.value ? 'active' : ''}`}
                  onClick={() => setStatus(tab.value)}>
            {tab.label}
          </button>
        ))}
      </div>

      {error && <div className="banner banner-error">{error}</div>}

      <div className="card table-card">
        <table className="table">
          <thead>
            <tr>
              <th>Reference no.</th>
              <th>Customer name</th>
              <th>Product</th>
              <th>Amount</th>
              <th>Applied on</th>
              <th>Status</th>
            </tr>
          </thead>
          <tbody>
            {loading && <tr><td colSpan={6} className="muted">Loading…</td></tr>}
            {!loading && applications.length === 0 && (
              <tr><td colSpan={6} className="muted">No applications here.</td></tr>
            )}
            {!loading && applications.map((a) => (
              <tr key={a.id} className="clickable" onClick={() => navigate(`/admin/applications/${a.id}`)}>
                <td>{a.referenceNo}</td>
                <td>{a.customerName ?? a.customerEmail}</td>
                <td>{a.productName}</td>
                <td>{formatAmount(a.amount)}</td>
                <td>{formatDate(a.createdAt)}</td>
                <td><StatusBadge status={a.status} /></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}
