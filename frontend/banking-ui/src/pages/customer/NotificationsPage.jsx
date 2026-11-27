import { useEffect, useState } from 'react';
import { getErrorMessage } from '../../api/client';
import { getNotifications, markAllNotificationsRead } from '../../api/notificationApi';
import { formatDateTime } from '../../utils/format';

// Design: docs/ui/09-customer-notifications.png (opened from the bell).
// Opening this page marks everything as read; new ones stay highlighted until you leave.
export default function NotificationsPage() {
  const [notifications, setNotifications] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    getNotifications()
      .then((list) => {
        setNotifications(list);
        if (list.some((n) => !n.isRead)) {
          markAllNotificationsRead().catch(() => {});
        }
      })
      .catch((err) => setError(getErrorMessage(err)))
      .finally(() => setLoading(false));
  }, []);

  return (
    <>
      <h1 className="page-title" style={{ marginBottom: 24 }}>Notifications</h1>

      {error && <div className="banner banner-error">{error}</div>}
      {loading && <p className="muted">Loading…</p>}

      {!loading && !error && notifications.length === 0 && (
        <div className="card empty-state muted">No notifications yet.</div>
      )}

      {notifications.length > 0 && (
        <div className="card table-card">
          {notifications.map((n) => (
            <div key={n.id} className={`notification ${n.isRead ? '' : 'unread'}`}>
              <span>{n.message}</span>
              <span className="hint">{formatDateTime(n.createdAt)}</span>
            </div>
          ))}
        </div>
      )}
    </>
  );
}
