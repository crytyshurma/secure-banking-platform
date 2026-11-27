import { useEffect, useState } from 'react';
import { Link, useLocation } from 'react-router-dom';
import { getMyApplications } from '../../api/applicationApi';
import { getErrorMessage } from '../../api/client';
import StatusBadge from '../../components/StatusBadge';
import { formatAmount, formatDate } from '../../utils/format';

// Design: docs/ui/07-customer-my-applications.png and 07b (empty state).
export default function MyApplicationsPage() {
  const location = useLocation();
  const [applications, setApplications] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Message passed from the Apply page after submitting.
  const successMessage = location.state?.message;

  useEffect(() => {
    getMyApplications()
      .then(setApplications)
      .catch((err) => setError(getErrorMessage(err)))
      .finally(() => setLoading(false));
  }, []);

  return (
    <>
      <div className="page-header">
        <h1 className="page-title">My Applications</h1>
        {applications.length > 0 && (
          <Link to="/products" className="btn btn-primary link-button">Browse products</Link>
        )}
      </div>

      {successMessage && <div className="banner banner-success">{successMessage}</div>}
      {error && <div className="banner banner-error">{error}</div>}
      {loading && <p className="muted">Loading…</p>}

      {!loading && !error && applications.length === 0 && (
        <div className="card empty-state">
          <strong>You haven&apos;t applied for any products yet</strong>
          <p className="muted">Applications you submit will appear here with their status.</p>
          <Link to="/products" className="btn btn-primary link-button">Browse products</Link>
        </div>
      )}

      {applications.length > 0 && (
        <div className="card table-card">
          <table className="table">
            <thead>
              <tr>
                <th>Reference no.</th>
                <th>Product</th>
                <th>Amount</th>
                <th>Applied on</th>
                <th>Status</th>
                <th>Remarks</th>
                <th>Last updated</th>
              </tr>
            </thead>
            <tbody>
              {applications.map((a) => (
                <tr key={a.id}>
                  <td>{a.referenceNo}</td>
                  <td>{a.productName}</td>
                  <td>{formatAmount(a.amount)}</td>
                  <td>{formatDate(a.createdAt)}</td>
                  <td><StatusBadge status={a.status} /></td>
                  <td className="wrap">{a.remarks ?? '—'}</td>
                  <td>{formatDate(a.updatedAt)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </>
  );
}
