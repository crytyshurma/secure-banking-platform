import client from './client';

// GET /api/notifications — newest first.
export async function getNotifications() {
  const response = await client.get('/api/notifications');
  return response.data;
}

// PUT /api/notifications/read-all
export async function markAllNotificationsRead() {
  await client.put('/api/notifications/read-all');
  // Tell the navbar bell to refresh its unread count.
  window.dispatchEvent(new Event('notifications-changed'));
}
