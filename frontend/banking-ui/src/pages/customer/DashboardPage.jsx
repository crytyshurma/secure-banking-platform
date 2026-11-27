import { Link } from 'react-router-dom';
import { useAuth } from '../../auth/AuthContext';

// Design: docs/ui/03-customer-dashboard.png
// Phase 2 shows the welcome line and the profile prompt.
// Application counts (Phase 3), the KYC prompt (Phase 4) and notifications (Phase 5) come later.
export default function DashboardPage() {
  const { user } = useAuth();

  return (
    <>
      <h1 className="page-title">Dashboard</h1>
      {/* Show the email until the customer has saved their name. */}
      <p className="muted" style={{ marginTop: 0 }}>Welcome back, {user.fullName ?? user.email}.</p>

      {!user.fullName && (
        <div className="banner banner-info banner-with-action">
          <div>
            <strong>Complete your profile</strong>
            <div>Add your name, phone, date of birth and address before applying for products.</div>
          </div>
          <Link to="/profile" className="btn btn-sm btn-primary" style={{ lineHeight: '32px' }}>
            Complete profile
          </Link>
        </div>
      )}
    </>
  );
}
