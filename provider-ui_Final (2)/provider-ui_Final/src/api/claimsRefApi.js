
import axios from "axios";

const API_BASE = "/api/ClaimsRef";

export const getAllCategories = (cancelToken) =>
  axios.get(`${API_BASE}/GetAll`, { cancelToken });

export const getCategoryByCode = (categoryCode) =>
  axios.get(`${API_BASE}/Get/0`, { params: { categoryCode } }); // controller uses query param

export const createCategory = (payload) =>
  axios.post(`${API_BASE}/Create`, payload);

export const updateCategory = (categoryCode, payload) =>
  axios.put(`${API_BASE}/Update/0`, payload, { params: { categoryCode } });

export const deleteCategory = (categoryCode) =>
  axios.delete(`${API_BASE}/Delete`, { params: { categoryCode } });

