
import axios from 'axios';

const API_BASE = '/api/Tariff';

export const getAllTariffs = () => axios.get(`${API_BASE}/GetAllTariffs`);
export const getTariffById = (id) => axios.get(`${API_BASE}/GetTariff/${id}`);
export const createTariff = (data) => axios.post(`${API_BASE}/CreateTariff`, data);
export const addMasterToCategory = (catId, data) => axios.post(`${API_BASE}/AddTariffMasterToCategory/${catId}`, data);
export const updateTariff = (catId, data) => axios.put(`${API_BASE}/UpdateTariff/${catId}`, data);
export const updateTariffMaster = (masterId, data) => axios.put(`${API_BASE}/UpdateTariffMaster/${masterId}`, data);
export const deleteTariffMaster = (masterId) => axios.delete(`${API_BASE}/DeleteTariffMaster/${masterId}`);
export const deleteTariff = (catId) => axios.delete(`${API_BASE}/DeleteTariff/${catId}`);