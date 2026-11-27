import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { getProducts } from '../../api/applicationApi';
import { getErrorMessage } from '../../api/client';
import { PRODUCT_CATEGORY } from '../../utils/format';

// Design: docs/ui/05-customer-products.png
export default function ProductsPage() {
  const [products, setProducts] = useState([]);
  const [error, setError] = useState('');

  useEffect(() => {
    getProducts()
      .then(setProducts)
      .catch((err) => setError(getErrorMessage(err)));
  }, []);

  return (
    <>
      <h1 className="page-title">Products</h1>
      <p className="muted" style={{ marginTop: 0, marginBottom: 24 }}>Choose a product to start an application.</p>

      {error && <div className="banner banner-error">{error}</div>}

      <div className="product-grid">
        {products.map((product) => (
          <div key={product.id} className="card" style={{ marginBottom: 0 }}>
            <div className="category">{PRODUCT_CATEGORY[product.type]}</div>
            <h2 className="section-title" style={{ marginBottom: 8 }}>{product.name}</h2>
            <p className="muted" style={{ marginTop: 0 }}>{product.description}</p>
            <Link to={`/apply/${product.id}`} className="btn btn-sm btn-primary link-button">Apply</Link>
          </div>
        ))}
      </div>
    </>
  );
}
