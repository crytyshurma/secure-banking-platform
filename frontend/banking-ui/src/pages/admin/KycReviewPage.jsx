import { useEffect, useState } from 'react';
import { getErrorMessage } from '../../api/client';
import { getAllKyc, openKycFile, updateKycStatus } from '../../api/kycApi';
import Modal from '../../components/Modal';
import StatusBadge from '../../components/StatusBadge';
import { DOCUMENT_TYPES, formatDate } from '../../utils/format';

const TABS = [
  { value: '', label: 'All' },
  { value: 'Pending', label: 'Pending' },
  { value: 'Verified', label: 'Verified' },
  { value: 'Rejected', label: 'Rejected' },
];

// Design: docs/ui/15-admin-kyc-review.png and 15b (reject with reason).
export default function KycReviewPage() {
  const [status, setStatus] = useState('');
  const [documents, setDocuments] = useState([]);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [rejecting, setRejecting] = useState(null); // the document being rejected
  const [reason, setReason] = useState('');

  async function loadDocuments() {
    try {
      setDocuments(await getAllKyc(status || undefined));
    } catch (err) {
      setError(getErrorMessage(err));
    }
  }

  // Reload whenever the selected tab changes.
  useEffect(() => {
    loadDocuments();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [status]);

  async function changeStatus(document, newStatus, remarks) {
    setError('');
    setSuccess('');
    try {
      await updateKycStatus(document.id, newStatus, remarks);
      setSuccess(`${DOCUMENT_TYPES[document.documentType]} for ${document.customerName ?? document.customerEmail} marked ${newStatus.toLowerCase()}.`);
      setRejecting(null);
      setReason('');
      await loadDocuments();
    } catch (err) {
      setError(getErrorMessage(err));
    }
  }

  async function handleView(id) {
    try {
      await openKycFile(id);
    } catch (err) {
      setError(getErrorMessage(err));
    }
  }

  return (
    <>
      <h1 className="page-title" style={{ marginBottom: 24 }}>KYC Review</h1>

      <div className="tabs">
        {TABS.map((tab) => (
          <button key={tab.value} className={`tab ${status === tab.value ? 'active' : ''}`}
                  onClick={() => setStatus(tab.value)}>
            {tab.label}
          </button>
        ))}
      </div>

      {error && <div className="banner banner-error">{error}</div>}
      {success && <div className="banner banner-success">{success}</div>}

      <div className="card table-card">
        <table className="table">
          <thead>
            <tr>
              <th>Customer name</th>
              <th>Document type</th>
              <th>File name</th>
              <th>Uploaded on</th>
              <th>Status</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {documents.length === 0 && (
              <tr><td colSpan={6} className="muted">No documents here.</td></tr>
            )}
            {documents.map((d) => (
              <tr key={d.id}>
                <td><strong>{d.customerName ?? d.customerEmail}</strong></td>
                <td>{DOCUMENT_TYPES[d.documentType]}</td>
                <td>{d.fileName}</td>
                <td>{formatDate(d.createdAt)}</td>
                <td><StatusBadge status={d.status} /></td>
                <td className="row-actions">
                  <button className="link-text" onClick={() => handleView(d.id)}>View</button>
                  {d.status === 'Pending' && (
                    <>
                      <button className="btn btn-sm btn-success" onClick={() => changeStatus(d, 'Verified')}>Verify</button>
                      <button className="btn btn-sm btn-danger-outline" onClick={() => setRejecting(d)}>Reject</button>
                    </>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {rejecting && (
        <Modal
          title="Reject document"
          onClose={() => setRejecting(null)}
          footer={
            <>
              <button className="btn btn-secondary" onClick={() => setRejecting(null)}>Cancel</button>
              <button className="btn btn-danger" disabled={!reason.trim()}
                      onClick={() => changeStatus(rejecting, 'Rejected', reason)}>
                Reject document
              </button>
            </>
          }
        >
          <p className="muted" style={{ marginTop: 0 }}>
            {rejecting.customerName ?? rejecting.customerEmail} · {DOCUMENT_TYPES[rejecting.documentType]} · {rejecting.fileName}
          </p>
          <label className="form-label" htmlFor="reason">Reason</label>
          <textarea id="reason" className="input" maxLength={500}
                    value={reason} onChange={(e) => setReason(e.target.value)} />
          <div className="hint">The customer will see this reason.</div>
        </Modal>
      )}
    </>
  );
}
