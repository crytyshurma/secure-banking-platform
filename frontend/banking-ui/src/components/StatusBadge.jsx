// Coloured pill for any status. Colours match the component sheet.
const COLOURS = {
  // Application
  Submitted: 'grey',
  UnderReview: 'blue',
  Approved: 'green',
  Rejected: 'red',
  // KYC document
  Pending: 'amber',
  Verified: 'green',
  // Sentiment
  Positive: 'green',
  Neutral: 'grey',
  Negative: 'red',
};

// "UnderReview" → "Under Review"
function toLabel(status) {
  return status.replace(/([a-z])([A-Z])/g, '$1 $2');
}

export default function StatusBadge({ status }) {
  const colour = COLOURS[status] ?? 'grey';
  return <span className={`badge badge-${colour}`}>{toLabel(status)}</span>;
}
