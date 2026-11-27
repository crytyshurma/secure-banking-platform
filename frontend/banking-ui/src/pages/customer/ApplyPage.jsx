import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { createApplication, getProducts } from '../../api/applicationApi';
import { getErrorMessage } from '../../api/client';
import { AMOUNT_LABEL, PRODUCT_CATEGORY } from '../../utils/format';

// Design: docs/ui/06-customer-apply.png — the amount field is hidden for a savings account.
export default function ApplyPage() {
  const { productId } = useParams();
  const navigate = useNavigate();
  const [product, setProduct] = useState(null);
  const [amount, setAmount] = useState('');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  // Find the chosen product from the product list.
  useEffect(() => {
    getProducts()
      .then((products) => {
        const found = products.find((p) => p.id === Number(productId));
        if (found) setProduct(found);
        else setError('Product not found.');
      })
      .catch((err) => setError(getErrorMessage(err)));
  }, [productId]);

  const needsAmount = product && product.type !== 'SavingsAccount';

  async function handleSubmit(e) {
    e.preventDefault();
    setError('');
    setSubmitting(true);
    try {
      await createApplication(product.id, needsAmount ? Number(amount) : null);
      // Show a success message on the My Applications page.
      navigate('/applications', { state: { message: 'Application submitted.' } });
    } catch (err) {
      setError(getErrorMessage(err));
      setSubmitting(false);
    }
  }

  return (
    <>
      <Link to="/products">← Back to products</Link>
      <h1 className="page-title" style={{ margin: '8px 0 24px' }}>Apply for a product</h1>

      <div className="card" style={{ maxWidth: 560 }}>
        {error && <div className="banner banner-error">{error}</div>}

        {product && (
          <form onSubmit={handleSubmit}>
            <div className="card" style={{ background: 'var(--color-table-header)', padding: 16 }}>
              <div className="category">{PRODUCT_CATEGORY[product.type]}</div>
              <strong>{product.name}</strong>
              <div className="muted">{product.description}</div>
            </div>

            {needsAmount && (
              <div className="form-field">
                <label className="form-label" htmlFor="amount">{AMOUNT_LABEL[product.type]} (₹)</label>
                <input id="amount" type="number" min="1" step="1" className="input" required
                       value={amount} onChange={(e) => setAmount(e.target.value)} />
              </div>
            )}

            <div className="banner banner-warning">Make sure your KYC documents are uploaded.</div>

            <div className="form-actions">
              <Link to="/products" className="btn btn-secondary link-button">Cancel</Link>
              <button type="submit" className="btn btn-primary" disabled={submitting}>
                {submitting ? 'Submitting…' : 'Submit'}
              </button>
            </div>
          </form>
        )}
      </div>
    </>
  );
}
