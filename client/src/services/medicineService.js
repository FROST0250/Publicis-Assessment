import axios from 'axios';

const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api'
});

export async function getMedicines(search = '') {
  const response = await api.get('/medicines', {
    params: search ? { search } : {}
  });
  return response.data;
}

export async function createMedicine(medicine) {
  const response = await api.post('/medicines', medicine);
  return response.data;
}

export async function updateMedicine(id, medicine) {
  const response = await api.put(`/medicines/${id}`, medicine);
  return response.data;
}

export async function deleteMedicine(id) {
  await api.delete(`/medicines/${id}`);
}
