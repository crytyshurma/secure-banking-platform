import { useEffect, useState } from 'react';
import { getErrorMessage } from '../../api/client';
import { getMyKyc, openKycFile, uploadKyc } from '../../api/kycApi';
import StatusBadge from '../../components/StatusBadge';
import { DOCUMENT_TYPES, formatDate } from '../../utils/format';

const MAX_SIZE = 5 * 1024 * 1024; // 5 MB, same limit as the API

// Design: docs/ui/08-customer-kyc.png
export default function KycPage() {
  const [documents, setDocuments] = useState([]);
  const [documentType, setDocumentType] = useState('Passport');
  const [file, setFile] = useState(null);
  const [fileInputKey, setFileInputKey] = useState(0); // changing it clears the file picker
  const [uploading, setUploading] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  async function loadDocuments() {
    try {
      setDocuments(await getMyKyc());
    } catch (err) {
      setError(getErrorMessage(err));
    }
  }

  useEffect(() => {
    loadDocuments();
  }, []);

  async function handleUpload(e) {
    e.preventDefault();
    setError('');
    setSuccess('');

    // Quick check in the browser; the API checks again (including the real file type).
    if (file.size > MAX_SIZE) {
      setError('The file is larger than 5 MB.');
      return;
    }

    setUploading(true);
    try {
      await uploadKyc(documentType, file);
      setSuccess(`${file.name} uploaded.`);
      setFile(null);
      setFileInputKey((k) => k + 1);
      await loadDocuments();
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setUploading(false);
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
      <h1 className="page-title" style={{ marginBottom: 24 }}>KYC Documents</h1>

      {error && <div className="banner banner-error">{error}</div>}
      {success && <div className="banner banner-success">{success}</div>}

      <form className="card" onSubmit={handleUpload}>
        <h2 className="section-title">Upload a document</h2>
        <div className="upload-row">
          <div className="form-field">
            <label className="form-label" htmlFor="documentType">Document type</label>
            <select id="documentType" className="input" value={documentType}
                    onChange={(e) => setDocumentType(e.target.value)}>
              {Object.entries(DOCUMENT_TYPES).map(([value, label]) => (
                <option key={value} value={value}>{label}</option>
              ))}
            </select>
          </div>
          <div className="form-field">
            <label className="form-label" htmlFor="file">File</label>
            <input key={fileInputKey} id="file" type="file" className="input file-input" required
                   accept=".pdf,.jpg,.jpeg,.png" onChange={(e) => setFile(e.target.files[0] ?? null)} />
            <div className="hint">PDF, JPG or PNG, max 5 MB</div>
          </div>
          <button type="submit" className="btn btn-primary" disabled={!file || uploading}>
            {uploading ? 'Uploading…' : 'Upload'}
          </button>
        </div>
      </form>

      <div className="card table-card">
        <h2 className="section-title" style={{ padding: '24px 24px 0' }}>My documents</h2>
        <table className="table">
          <thead>
            <tr>
              <th>Document type</th>
              <th>File name</th>
              <th>Uploaded on</th>
              <th>Status</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {documents.length === 0 && (
              <tr><td colSpan={5} className="muted">No documents uploaded yet.</td></tr>
            )}
            {documents.map((d) => (
              <tr key={d.id}>
                <td><strong>{DOCUMENT_TYPES[d.documentType]}</strong></td>
                <td>{d.fileName}</td>
                <td>{formatDate(d.createdAt)}</td>
                <td className="wrap">
                  <StatusBadge status={d.status} />
                  {d.status === 'Rejected' && d.remarks && <div className="error-text">{d.remarks}</div>}
                </td>
                <td style={{ textAlign: 'right' }}>
                  <button className="link-text" onClick={() => handleView(d.id)}>View</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}
