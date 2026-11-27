import { NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import NotificationBell from './NotificationBell';

// Menu links for each role (see docs/ARCHITECTURE.md → Roles).
const MENUS = {
  Customer: [
    { to: '/dashboard', label: 'Dashboard' },
    { to: '/products', label: 'Products' },
    { to: '/applications', label: 'My Applications' },
    { to: '/kyc', label: 'KYC Documents' },
    { to: '/tickets', label: 'Support' },
    { to: '/profile', label: 'Profile' },
  ],
  Agent: [{ to: '/agent/tickets', label: 'Ticket Queue' }],
  Admin: [
    { to: '/admin/applications', label: 'Applications' },
    { to: '/admin/kyc', label: 'KYC Review' },
    { to: '/admin/agents', label: 'Agents' },
  ],
};

export default function Navbar() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  function handleLogout() {
    logout();
    navigate('/login');
  }

  return (
    <header className="navbar">
      <span className="navbar-logo">SecureBank</span>

      <nav className="navbar-links">
        {MENUS[user.role].map((item) => (
          <NavLink key={item.to} to={item.to} className="navbar-link">
            {item.label}
          </NavLink>
        ))}
      </nav>

      <div className="navbar-right">
        {user.role === 'Customer' && <NotificationBell />}
        <span className="muted navbar-email">{user.email}</span>
        <span className="role-tag">{user.role}</span>
        <button className="btn btn-sm btn-secondary" onClick={handleLogout}>
          Log out
        </button>
      </div>
    </header>
  );
}
