import { useEffect, useState } from 'react';

const emptyForm = {
  fullName: '',
  notes: '',
  expiryDate: '',
  quantity: '',
  price: '',
  brand: ''
};

function toDateInputValue(value) {
  if (!value) {
    return '';
  }

  return new Date(value).toISOString().slice(0, 10);
}

function MedicineForm({ editingMedicine, onCancelEdit, onSave, saving }) {
  const [form, setForm] = useState(emptyForm);
  const [errors, setErrors] = useState({});

  useEffect(() => {
    if (editingMedicine) {
      setForm({
        fullName: editingMedicine.fullName,
        notes: editingMedicine.notes,
        expiryDate: toDateInputValue(editingMedicine.expiryDate),
        quantity: String(editingMedicine.quantity),
        price: String(editingMedicine.price),
        brand: editingMedicine.brand
      });
      setErrors({});
    } else {
      setForm(emptyForm);
      setErrors({});
    }
  }, [editingMedicine]);

  const updateField = (event) => {
    const { name, value } = event.target;
    setForm((current) => ({ ...current, [name]: value }));
  };

  const validate = () => {
    const nextErrors = {};

    if (!form.fullName.trim()) nextErrors.fullName = 'Full name is required.';
    if (!form.notes.trim()) nextErrors.notes = 'Notes are required.';
    if (!form.expiryDate) nextErrors.expiryDate = 'Expiry date is required.';
    if (form.quantity === '') nextErrors.quantity = 'Quantity is required.';
    if (Number(form.quantity) < 0) nextErrors.quantity = 'Quantity cannot be negative.';
    if (form.price === '') nextErrors.price = 'Price is required.';
    if (Number(form.price) < 0) nextErrors.price = 'Price cannot be negative.';
    if (!form.brand.trim()) nextErrors.brand = 'Brand is required.';

    setErrors(nextErrors);
    return Object.keys(nextErrors).length === 0;
  };

  const handleSubmit = async (event) => {
    event.preventDefault();

    if (!validate()) {
      return;
    }

    const saved = await onSave({
      fullName: form.fullName.trim(),
      notes: form.notes.trim(),
      expiryDate: form.expiryDate,
      quantity: Number(form.quantity),
      price: Number(form.price),
      brand: form.brand.trim()
    });

    if (saved) {
      setForm(emptyForm);
      setErrors({});
    }
  };

  return (
    <form className="medicine-form" onSubmit={handleSubmit}>
      <div className="form-heading">
        <h2>{editingMedicine ? 'Edit Medicine' : 'Add Medicine'}</h2>
        {editingMedicine && (
          <button className="link-button" type="button" onClick={onCancelEdit}>
            Cancel
          </button>
        )}
      </div>

      <label>
        Full Name
        <input
          name="fullName"
          onChange={updateField}
          type="text"
          value={form.fullName}
        />
        {errors.fullName && <span className="field-error">{errors.fullName}</span>}
      </label>

      <label>
        Notes
        <textarea
          name="notes"
          onChange={updateField}
          rows="4"
          value={form.notes}
        />
        {errors.notes && <span className="field-error">{errors.notes}</span>}
      </label>

      <div className="form-row">
        <label>
          Expiry Date
          <input
            name="expiryDate"
            onChange={updateField}
            type="date"
            value={form.expiryDate}
          />
          {errors.expiryDate && <span className="field-error">{errors.expiryDate}</span>}
        </label>

        <label>
          Brand
          <input
            name="brand"
            onChange={updateField}
            type="text"
            value={form.brand}
          />
          {errors.brand && <span className="field-error">{errors.brand}</span>}
        </label>
      </div>

      <div className="form-row">
        <label>
          Quantity
          <input
            min="0"
            name="quantity"
            onChange={updateField}
            type="number"
            value={form.quantity}
          />
          {errors.quantity && <span className="field-error">{errors.quantity}</span>}
        </label>

        <label>
          Price
          <input
            min="0"
            name="price"
            onChange={updateField}
            step="0.01"
            type="number"
            value={form.price}
          />
          {errors.price && <span className="field-error">{errors.price}</span>}
        </label>
      </div>

      <button className="primary-button" disabled={saving} type="submit">
        {saving ? 'Saving...' : editingMedicine ? 'Update Medicine' : 'Add Medicine'}
      </button>
    </form>
  );
}

export default MedicineForm;
