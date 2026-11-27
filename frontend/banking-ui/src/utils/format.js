// "2026-09-02T10:15:00Z" → "02 Sep 2026"
export function formatDate(value) {
  if (!value) return '—';
  return new Date(value).toLocaleDateString('en-GB', {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
  });
}

// "2026-11-24T10:15:00Z" → "24 Nov 2026, 15:45" (shown in the user's local time)
export function formatDateTime(value) {
  if (!value) return '—';
  return new Date(value).toLocaleString('en-GB', {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
}

// 300000 → "₹3,00,000" (Indian digit grouping). Empty amount → "—".
export function formatAmount(value) {
  if (value == null) return '—';
  return '₹' + Number(value).toLocaleString('en-IN', { maximumFractionDigits: 2 });
}

// Short category shown above each product name.
export const PRODUCT_CATEGORY = {
  SavingsAccount: 'Account',
  CreditCard: 'Card',
  PersonalLoan: 'Loan',
  FixedDeposit: 'Deposit',
};

// KYC document types as the API sends them → how we show them.
export const DOCUMENT_TYPES = {
  Passport: 'Passport',
  NationalId: 'National ID',
  DrivingLicence: 'Driving Licence',
  ProofOfAddress: 'Proof of Address',
  IncomeProof: 'Income Proof',
};

// What the amount means for each product (savings accounts have no amount).
export const AMOUNT_LABEL = {
  CreditCard: 'Requested card limit',
  PersonalLoan: 'Loan amount',
  FixedDeposit: 'Deposit amount',
};
