import { useState } from 'react';
import { Link, Navigate, useNavigate } from 'react-router-dom';
import { register } from '../api/authApi';
import { getErrorMessage } from '../api/client';
import { useAuth } from '../auth/AuthContext';
import { homePathFor } from '../auth/authStorage';

// Same rule as the API: at least 8 characters, with a letter and a number.
const PASSWORD_RULE = /^(?=.*[A-Za-z])(?=.*\d).{8,}$/;

// Design: docs/ui/02-register.png — customers only.
export default function RegisterPage() {
  const { user, login } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  if (user) {
    return <Navigate to={homePathFor(user.role)} replace />;
  }

  const passwordsMismatch = confirmPassword.length > 0 && password !== confirmPassword;

  async function handleSubmit(e) {
    e.preventDefault();
    setError('');

    if (!PASSWORD_RULE.test(password)) {
      setError('Password must be at least 8 characters, with a letter and a number.');
      return;
    }
    if (password !== confirmPassword) {
      setError('Passwords do not match.');
      return;
    }

    setSubmitting(true);
    try {
      // The API logs the new customer in straight away.
      const result = await register(email, password);
      login(result);
      navigate('/profile');
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="auth-page">
      <div className="auth-logo">SecureBank</div>
      <form className="card auth-card" onSubmit={handleSubmit}>
        <h1 className="page-title">Create your account</h1>
        <p className="muted" style={{ marginTop: 0 }}>For SecureBank customers.</p>

        {error && <div className="banner banner-error">{error}</div>}

        <div className="form-field">
          <label className="form-label" htmlFor="email">Email</label>
          <input id="email" type="email" className="input" required autoComplete="email"
                 value={email} onChange={(e) => setEmail(e.target.value)} />
        </div>

        <div className="form-field">
          <label className="form-label" htmlFor="password">Password</label>
          <input id="password" type="password" className="input" required autoComplete="new-password"
                 value={password} onChange={(e) => setPassword(e.target.value)} />
          <div className="hint">Minimum 8 characters, with at least one letter and one number.</div>
        </div>

        <div className="form-field">
          <label className="form-label" htmlFor="confirmPassword">Confirm password</label>
          <input id="confirmPassword" type="password" required autoComplete="new-password"
                 className={`input ${passwordsMismatch ? 'input-error' : ''}`}
                 value={confirmPassword} onChange={(e) => setConfirmPassword(e.target.value)} />
          {passwordsMismatch && <div className="error-text">Passwords do not match</div>}
        </div>

        <button type="submit" className="btn btn-primary" disabled={submitting}>
          {submitting ? 'Creating account…' : 'Create account'}
        </button>

        <p className="auth-footer muted">
          Already have an account? <Link to="/login">Log in</Link>
        </p>
      </form>
    </div>
  );
}
