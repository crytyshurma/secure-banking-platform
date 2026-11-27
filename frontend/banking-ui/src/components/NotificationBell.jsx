import { useEffect, useState } from 'react';
import { Link, useLocation } from 'react-router-dom';
import { getNotifications } from '../api/notificationApi';

// Bell icon in the customer's navbar with the number of unread notifications.
// The count refreshes on every page change and right after notifications are marked read.
export default function NotificationBell() {
  const location = useLocation();
  const [unread, setUnread] = useState(0);

  useEffect(() => {
    function refresh() {
      getNotifications()
        .then((list) => setUnread(list.filter((n) => !n.isRead).length))
        .catch(() => setUnread(0));
    }

    refresh();
    window.addEventListener('notifications-changed', refresh);
    return () => window.removeEventListener('notifications-changed', refresh);
  }, [location.pathname]);

  return (
    <Link to="/notifications" className="bell" aria-label={`Notifications (${unread} unread)`}>
      <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2"
           strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
        <path d="M6 8a6 6 0 0 1 12 0c0 7 3 9 3 9H3s3-2 3-9" />
        <path d="M10.3 21a1.94 1.94 0 0 0 3.4 0" />
      </svg>
      {unread > 0 && <span className="bell-count">{unread}</span>}
    </Link>
  );
}
