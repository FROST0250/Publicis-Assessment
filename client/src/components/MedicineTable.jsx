function getRowClass(medicine) {
  const today = new Date();
  today.setHours(0, 0, 0, 0);

  const expiry = new Date(medicine.expiryDate);
  expiry.setHours(0, 0, 0, 0);

  const daysUntilExpiry = Math.ceil((expiry - today) / (1000 * 60 * 60 * 24));

  if (daysUntilExpiry < 30) {
    return 'row-expiring';
  }

  if (medicine.quantity < 10) {
    return 'row-low-stock';
  }

  return '';
}

function formatDate(value) {
  return new Intl.DateTimeFormat('en', {
    day: '2-digit',
    month: 'short',
    year: 'numeric'
  }).format(new Date(value));
}

function formatCurrency(value) {
  return new Intl.NumberFormat('en', {
    currency: 'USD',
    style: 'currency'
  }).format(value);
}

function MedicineTable({ loading, medicines, onDelete, onEdit }) {
  if (loading) {
    return <div className="state-message">Loading medicines...</div>;
  }

  if (!medicines.length) {
    return <div className="state-message">No medicines found.</div>;
  }

  return (
    <div className="table-wrap">
      <table className="medicine-table">
        <thead>
          <tr>
            <th>Name</th>
            <th>Brand</th>
            <th>Expiry Date</th>
            <th>Quantity</th>
            <th>Price</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {medicines.map((medicine) => (
            <tr className={getRowClass(medicine)} key={medicine.id}>
              <td data-label="Name">{medicine.fullName}</td>
              <td data-label="Brand">{medicine.brand}</td>
              <td data-label="Expiry Date">{formatDate(medicine.expiryDate)}</td>
              <td data-label="Quantity">{medicine.quantity}</td>
              <td data-label="Price">{formatCurrency(medicine.price)}</td>
              <td data-label="Actions">
                <div className="action-group">
                  <button className="secondary-button" type="button" onClick={() => onEdit(medicine)}>
                    Edit
                  </button>
                  <button className="danger-button" type="button" onClick={() => onDelete(medicine.id)}>
                    Delete
                  </button>
                </div>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default MedicineTable;
