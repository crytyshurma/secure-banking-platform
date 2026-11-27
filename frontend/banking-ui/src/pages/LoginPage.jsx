import { useState } from 'react';
import { Link, Navigate, useNavigate } from 'react-router-dom';
import { login as loginApi } from '../api/authApi';
import { getErrorMessage } from '../api/client';
import { useAuth } from '../auth/AuthContext';
import { homePathFor } from '../auth/authStorage';

// Design: docs/ui/01-login.png — one login page for all three roles.
export default function LoginPage() {
  const { user, login } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  // Already logged in → go straight to the right home page.
  if (user) {
    return <Navigate to={homePathFor(user.role)} replace />;
  }

  async function handleSubmit(e) {
    e.preventDefault();
    setError('');
    setSubmitting(true);
    try {
      const result = await loginApi(email, password);
      login(result);
      navigate(homePathFor(result.role));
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
        <h1 className="page-title">Log in</h1>
        <p className="muted" style={{ marginTop: 0 }}>Customers, agents and admins use the same login.</p>

        {error && <div className="banner banner-error">{error}</div>}

        <div className="form-field">
          <label className="form-label" htmlFor="email">Email</label>
          <input id="email" type="email" className="input" required autoComplete="email"
                 value={email} onChange={(e) => setEmail(e.target.value)} />
        </div>

        <div className="form-field">
          <label className="form-label" htmlFor="password">Password</label>
          <input id="password" type="password" className="input" required autoComplete="current-password"
                 value={password} onChange={(e) => setPassword(e.target.value)} />
        </div>

        <button type="submit" className="btn btn-primary" disabled={submitting}>
          {submitting ? 'Logging in…' : 'Log in'}
        </button>

        <p className="auth-footer muted">
          New customer? <Link to="/register">Register</Link>
        </p>
      </form>
    </div>
  );
}
