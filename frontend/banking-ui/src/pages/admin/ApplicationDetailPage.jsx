import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { getApplication, updateApplicationStatus } from '../../api/applicationApi';
import { getErrorMessage } from '../../api/client';
import { openKycFile } from '../../api/kycApi';
import Modal from '../../components/Modal';
import StatusBadge from '../../components/StatusBadge';
import { DOCUMENT_TYPES, formatAmount, formatDate } from '../../utils/format';

// Design: docs/ui/14b-admin-application-detail.png and 14c (reject confirmation).
export default function ApplicationDetailPage() {
  const { id } = useParams();
  const [application, setApplication] = useState(null);
  const [remarks, setRemarks] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [saving, setSaving] = useState(false);
  const [confirmReject, setConfirmReject] = useState(false);

  useEffect(() => {
    getApplication(id)
      .then((a) => {
        setApplication(a);
        setRemarks(a.remarks ?? '');
      })
      .catch((err) => setError(getErrorMessage(err)));
  }, [id]);

  async function changeStatus(status) {
    setError('');
    setSuccess('');
    setSaving(true);
    try {
      const updated = await updateApplicationStatus(id, status, remarks);
      setApplication(updated);
      setSuccess('Status updated.');
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSaving(false);
      setConfirmReject(false);
    }
  }

  async function handleViewDocument(documentId) {
    try {
      await openKycFile(documentId);
    } catch (err) {
      setError(getErrorMessage(err));
    }
  }

  function handleRejectClick() {
    setError('');
    setSuccess('');
    if (!remarks.trim()) {
      setError('Please add remarks explaining why the application is rejected.');
      return;
    }
    setConfirmReject(true);
  }

  if (!application) {
    return error ? <div className="banner banner-error">{error}</div> : <p className="muted">Loading…</p>;
  }

  // Approved and Rejected are final, so the decision buttons are hidden.
  const isDecided = application.status === 'Approved' || application.status === 'Rejected';
  const customerName = application.customerName ?? application.customerEmail;

  return (
    <>
      <Link to="/admin/applications">← Back to applications</Link>
      <div style={{ display: 'flex', alignItems: 'center', gap: 12, margin: '8px 0 24px' }}>
        <h1 className="page-title" style={{ margin: 0 }}>{application.referenceNo}</h1>
        <StatusBadge status={application.status} />
      </div>

      {error && <div className="banner banner-error">{error}</div>}
      {success && <div className="banner banner-success">{success}</div>}

      <div className="two-columns">
        <div>
          <div className="card">
            <h2 className="section-title">Customer profile</h2>
            <dl className="details">
              <dt>Full name</dt><dd>{application.customerName ?? '—'}</dd>
              <dt>Email</dt><dd>{application.customerEmail}</dd>
              <dt>Phone</dt><dd>{application.customerPhone ?? '—'}</dd>
              <dt>Date of birth</dt><dd>{formatDate(application.customerDateOfBirth)}</dd>
              <dt>Address</dt><dd>{application.customerAddress ?? '—'}</dd>
            </dl>
          </div>

          <div className="card">
            <h2 className="section-title">Application details</h2>
            <dl className="details">
              <dt>Product</dt><dd>{application.productName}</dd>
              <dt>Amount</dt><dd>{formatAmount(application.amount)}</dd>
              <dt>Applied on</dt><dd>{formatDate(application.createdAt)}</dd>
              <dt>Last updated</dt><dd>{formatDate(application.updatedAt)}</dd>
            </dl>
          </div>
        </div>

        {/* Right column: KYC documents and the decision */}
        <div>
          <div className="card">
            <h2 className="section-title">KYC documents</h2>
            {application.kycDocuments.length === 0 && <p className="muted">No documents uploaded.</p>}
            {application.kycDocuments.map((doc) => (
              <div key={doc.id} className="document-row">
                <div>
                  <strong>{DOCUMENT_TYPES[doc.documentType]}</strong>
                  <div className="hint">{doc.fileName}</div>
                </div>
                <div className="row-actions">
                  <StatusBadge status={doc.status} />
                  <button className="link-text" onClick={() => handleViewDocument(doc.id)}>View</button>
                </div>
              </div>
            ))}
          </div>

          <div className="card">
            <h2 className="section-title">Decision</h2>
            {isDecided ? (
              <>
                <p>This application was <strong>{application.status.toLowerCase()}</strong>.</p>
                <p className="muted">Remarks: {application.remarks ?? '—'}</p>
              </>
            ) : (
              <>
                <div className="form-field">
                  <label className="form-label" htmlFor="remarks">Remarks</label>
                  <textarea id="remarks" className="input" maxLength={500}
                            value={remarks} onChange={(e) => setRemarks(e.target.value)} />
                  <div className="hint">Shown to the customer. Required when rejecting.</div>
                </div>
                <div className="form-actions">
                  {application.status === 'Submitted' && (
                    <button className="btn btn-secondary" disabled={saving} onClick={() => changeStatus('UnderReview')}>
                      Mark Under Review
                    </button>
                  )}
                  <button className="btn btn-danger" disabled={saving} onClick={handleRejectClick}>Reject</button>
                  <button className="btn btn-success" disabled={saving} onClick={() => changeStatus('Approved')}>Approve</button>
                </div>
              </>
            )}
          </div>
        </div>
      </div>

      {confirmReject && (
        <Modal
          title={`Reject application ${application.referenceNo}?`}
          onClose={() => setConfirmReject(false)}
          footer={
            <>
              <button className="btn btn-secondary" onClick={() => setConfirmReject(false)}>Cancel</button>
              <button className="btn btn-danger" disabled={saving} onClick={() => changeStatus('Rejected')}>
                Reject application
              </button>
            </>
          }
        >
          <p className="muted" style={{ margin: 0 }}>
            {customerName} will see your remarks: &ldquo;{remarks}&rdquo;
          </p>
        </Modal>
      )}
    </>
  );
}
