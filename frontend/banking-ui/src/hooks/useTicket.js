import { useEffect, useState } from 'react';
import { getErrorMessage } from '../api/client';
import { addTicketMessage, getTicket } from '../api/ticketApi';

// Loading one ticket and sending replies — the same for customers and agents.
export default function useTicket(id) {
  const [ticket, setTicket] = useState(null);
  const [reply, setReply] = useState('');
  const [sending, setSending] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    getTicket(id)
      .then(setTicket)
      .catch((err) => setError(getErrorMessage(err)));
  }, [id]);

  async function send() {
    setError('');
    setSending(true);
    try {
      setTicket(await addTicketMessage(id, reply));
      setReply('');
    } catch (err) {
      setError(getErrorMessage(err));
    } finally {
      setSending(false);
    }
  }

  return { ticket, reply, setReply, send, sending, error };
}
