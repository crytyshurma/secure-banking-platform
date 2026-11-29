import { Navigate, Route, Routes } from 'react-router-dom';
import Layout from './components/Layout';
import ProtectedRoute from './components/ProtectedRoute';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import DashboardPage from './pages/customer/DashboardPage';
import ProfilePage from './pages/customer/ProfilePage';
import ProductsPage from './pages/customer/ProductsPage';
import ApplyPage from './pages/customer/ApplyPage';
import MyApplicationsPage from './pages/customer/MyApplicationsPage';
import AgentsPage from './pages/admin/AgentsPage';
import ApplicationsPage from './pages/admin/ApplicationsPage';
import ApplicationDetailPage from './pages/admin/ApplicationDetailPage';
import KycPage from './pages/customer/KycPage';
import NotificationsPage from './pages/customer/NotificationsPage';
import KycReviewPage from './pages/admin/KycReviewPage';
import TicketsPage from './pages/customer/TicketsPage';
import TicketDetailPage from './pages/customer/TicketDetailPage';
import TicketQueuePage from './pages/agent/TicketQueuePage';
import AgentTicketPage from './pages/agent/AgentTicketPage';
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
          <Route path="/products" element={<ProductsPage />} />
          <Route path="/apply/:productId" element={<ApplyPage />} />
          <Route path="/applications" element={<MyApplicationsPage />} />
          <Route path="/kyc" element={<KycPage />} />
          <Route path="/notifications" element={<NotificationsPage />} />
          <Route path="/tickets" element={<TicketsPage />} />
          <Route path="/tickets/:id" element={<TicketDetailPage />} />
        </Route>

        <Route element={<ProtectedRoute roles={['Agent']} />}>
          <Route path="/agent/tickets" element={<TicketQueuePage />} />
          <Route path="/agent/tickets/:id" element={<AgentTicketPage />} />
        </Route>

        <Route element={<ProtectedRoute roles={['Admin']} />}>
          <Route path="/admin/applications" element={<ApplicationsPage />} />
          <Route path="/admin/applications/:id" element={<ApplicationDetailPage />} />
          <Route path="/admin/kyc" element={<KycReviewPage />} />
          <Route path="/admin/agents" element={<AgentsPage />} />
        </Route>
      </Route>

      <Route path="*" element={<NotFoundPage />} />
    </Routes>
  );
}
