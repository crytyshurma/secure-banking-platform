import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import { homePathFor } from '../auth/authStorage';

// Wraps pages that need a login. If nobody is logged in → Login page.
// If the user's role isn't allowed here → their own home page.
// (This only hides pages; the API checks the role again on every request.)
export default function ProtectedRoute({ roles }) {
  const { user } = useAuth();

  if (!user) {
    return <Navigate to="/login" replace />;
  }
  if (!roles.includes(user.role)) {
    return <Navigate to={homePathFor(user.role)} replace />;
  }
  return <Outlet />;
}
