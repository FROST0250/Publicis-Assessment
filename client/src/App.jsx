import { useCallback, useEffect, useState } from 'react';
import MedicineForm from './components/MedicineForm.jsx';
import MedicineTable from './components/MedicineTable.jsx';
import SearchBar from './components/SearchBar.jsx';
import {
  createMedicine,
  deleteMedicine,
  getMedicines,
  updateMedicine
} from './services/medicineService.js';

const initialAlert = { type: '', message: '' };

function App() {
  const [medicines, setMedicines] = useState([]);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);
  const [editingMedicine, setEditingMedicine] = useState(null);
  const [alert, setAlert] = useState(initialAlert);

  const loadMedicines = useCallback(async (searchTerm = '') => {
    setLoading(true);
    setAlert(initialAlert);

    try {
      const data = await getMedicines(searchTerm);
      setMedicines(data);
    } catch (error) {
      setAlert({
        type: 'error',
        message: error.response?.data?.title || 'Unable to load medicines. Please try again.'
      });
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    const timerId = window.setTimeout(() => {
      loadMedicines(search);
    }, 300);

    return () => window.clearTimeout(timerId);
  }, [search, loadMedicines]);

  const handleSave = async (medicine) => {
    setSaving(true);
    setAlert(initialAlert);

    try {
      if (editingMedicine) {
        await updateMedicine(editingMedicine.id, medicine);
        setAlert({ type: 'success', message: 'Medicine updated successfully.' });
      } else {
        await createMedicine(medicine);
        setAlert({ type: 'success', message: 'Medicine added successfully.' });
      }

      setEditingMedicine(null);
      await loadMedicines(search);
      return true;
    } catch (error) {
      setAlert({
        type: 'error',
        message: error.response?.data?.title || 'Unable to save medicine. Please check the form.'
      });
      return false;
    } finally {
      setSaving(false);
    }
  };

  const handleDelete = async (id) => {
    const confirmed = window.confirm('Delete this medicine?');
    if (!confirmed) {
      return;
    }

    setAlert(initialAlert);

    try {
      await deleteMedicine(id);
      setAlert({ type: 'success', message: 'Medicine deleted successfully.' });
      await loadMedicines(search);
    } catch (error) {
      setAlert({
        type: 'error',
        message: error.response?.data?.title || 'Unable to delete medicine.'
      });
    }
  };

  const handleEdit = (medicine) => {
    setEditingMedicine(medicine);
    setAlert(initialAlert);
    window.scrollTo({ top: 0, behavior: 'smooth' });
  };

  const handleCancelEdit = () => {
    setEditingMedicine(null);
  };

  return (
    <main className="app-shell">
      <section className="page-heading">
        <div>
          <p className="eyebrow">Medicine inventory</p>
          <h1>ABC Pharmacy</h1>
        </div>
      </section>

      {alert.message && (
        <div className={`alert alert-${alert.type}`} role="alert">
          {alert.message}
        </div>
      )}

      <section className="content-grid">
        <div className="card form-card">
          <MedicineForm
            editingMedicine={editingMedicine}
            onCancelEdit={handleCancelEdit}
            onSave={handleSave}
            saving={saving}
          />
        </div>

        <div className="card table-card">
          <div className="table-toolbar">
            <div>
              <h2>Medicine List</h2>
              <p>{medicines.length} item{medicines.length === 1 ? '' : 's'} found</p>
            </div>
            <SearchBar value={search} onChange={setSearch} />
          </div>

          <MedicineTable
            loading={loading}
            medicines={medicines}
            onDelete={handleDelete}
            onEdit={handleEdit}
          />
        </div>
      </section>
    </main>
  );
}

export default App;
