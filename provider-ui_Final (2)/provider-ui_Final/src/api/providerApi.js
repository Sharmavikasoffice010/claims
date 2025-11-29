import axios from 'axios';

const API_BASE = '/api/Providers';  

export const getAllProviders = () => axios.get(`${API_BASE}/All`);
export const getProviderById = (id) => axios.get(`${API_BASE}/${id}`);
export const createProvider = (dto) => axios.post(`${API_BASE}/CreateProvider`, dto);
export const updateProvider = (dto) => axios.put(`${API_BASE}/UpdateProvider`, dto);
export const deleteProvider = (id) => axios.delete(`${API_BASE}/DeleteProviderById`, {
  params: { ProviderId: id }
});
