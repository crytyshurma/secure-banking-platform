import { useEffect, useState } from 'react';
import { getProfile, saveProfile } from '../../api/profileApi';
import { getErrorMessage } from '../../api/client';
import { useAuth } from '../../auth/AuthContext';

const EMPTY_FORM = { fullName: '', phone: '', dateOfBirth: '', address: '' };

// Design: docs/ui/04-customer-profile.png
export default function ProfilePage() {
  const { updateUser } = useAuth();
  const [email, setEmail] = useState('');
  const [form, setForm] = useState(EMPTY_FORM);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  // Load the saved profile once when the page opens.
  useEffect(() => {
    getProfile()
      .then((profile) => {
        setEmail(profile.email);
        setForm({
          fullName: profile.fullName ?? '',
          phone: profile.phone ?? '',
          dateOfBirth: profile.dateOfBirth ?? '',
          address: profile.address ?? '',
        });
      })
      .catch((err) => setError(getErrorMessage(err)))
      .finally(() => setLoading(false));
  }, []);

  // One change handler for every field: uses the input's "name" attribute.
  function handleChange(e) {
    setForm({ ...form, [e.target.name]: e.target.value });
  }

  async function handleSubmit(e) {
    e.preventDefault();
    setError('');
    setSuccess('');
    setSaving(true);
    try {
      const saved = await saveProfile(form);
      updateUser({ fullName: saved.fullName });
      setSuccess('Profile saved.');
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSaving(false);
    }
  }

  if (loading) {
    return <p className="muted">Loading profile…</p>;
  }

  return (
    <>
      <h1 className="page-title" style={{ marginBottom: 24 }}>Profile</h1>

      <form className="card" style={{ maxWidth: 560 }} onSubmit={handleSubmit}>
        <h2 className="section-title">Personal details</h2>

        {error && <div className="banner banner-error">{error}</div>}
        {success && <div className="banner banner-success">{success}</div>}

        <div className="form-field">
          <label className="form-label" htmlFor="email">Email</label>
          <input id="email" className="input" value={email} readOnly />
          <div className="hint">Email can&apos;t be changed.</div>
        </div>

        <div className="form-field">
          <label className="form-label" htmlFor="fullName">Full name</label>
          <input id="fullName" name="fullName" className="input" required maxLength={100}
                 value={form.fullName} onChange={handleChange} />
        </div>

        <div className="form-row">
          <div className="form-field">
            <label className="form-label" htmlFor="phone">Phone</label>
            <input id="phone" name="phone" className="input" required maxLength={20}
                   placeholder="+91 98201 45672" value={form.phone} onChange={handleChange} />
          </div>
          <div className="form-field">
            <label className="form-label" htmlFor="dateOfBirth">Date of birth</label>
            <input id="dateOfBirth" name="dateOfBirth" type="date" className="input" required
                   value={form.dateOfBirth} onChange={handleChange} />
          </div>
        </div>

        <div className="form-field">
          <label className="form-label" htmlFor="address">Address</label>
          <textarea id="address" name="address" className="input" required maxLength={500}
                    value={form.address} onChange={handleChange} />
        </div>

        <div className="form-actions">
          <button type="submit" className="btn btn-primary" disabled={saving}>
            {saving ? 'Saving…' : 'Save'}
          </button>
        </div>
      </form>
    </>
  );
}
