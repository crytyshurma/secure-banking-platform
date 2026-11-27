import { Navigate, Route, Routes } from 'react-router-dom';
import Layout from './components/Layout';
import ProtectedRoute from './components/ProtectedRoute';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import DashboardPage from './pages/customer/DashboardPage';
import ProfilePage from './pages/customer/ProfilePage';
import AgentsPage from './pages/admin/AgentsPage';
import ComingSoonPage from './pages/ComingSoonPage';
import NotFoundPage from './pages/NotFoundPage';

// All pages and their URLs. Each role can only open its own pages.
export default function App() {
  return (
    <Routes>
      {/* Public */}
      <Route path="/" element={<Navigate to="/login" replace />} />
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />

      {/* Logged-in pages share the navbar layout */}
      <Route element={<Layout />}>
        <Route element={<ProtectedRoute roles={['Customer']} />}>
          <Route path="/dashboard" element={<DashboardPage />} />
          <Route path="/profile" element={<ProfilePage />} />
          <Route path="/products" element={<ComingSoonPage title="Products" phase={3} />} />
          <Route path="/applications" element={<ComingSoonPage title="My Applications" phase={3} />} />
          <Route path="/kyc" element={<ComingSoonPage title="KYC Documents" phase={4} />} />
          <Route path="/tickets" element={<ComingSoonPage title="My Support Tickets" phase={6} />} />
        </Route>

        <Route element={<ProtectedRoute roles={['Agent']} />}>
          <Route path="/agent/tickets" element={<ComingSoonPage title="Ticket Queue" phase={6} />} />
        </Route>

        <Route element={<ProtectedRoute roles={['Admin']} />}>
          <Route path="/admin/applications" element={<ComingSoonPage title="Applications" phase={3} />} />
          <Route path="/admin/kyc" element={<ComingSoonPage title="KYC Review" phase={4} />} />
          <Route path="/admin/products" element={<ComingSoonPage title="Products" phase={3} />} />
          <Route path="/admin/agents" element={<AgentsPage />} />
        </Route>
      </Route>

      <Route path="*" element={<NotFoundPage />} />
    </Routes>
  );
}
