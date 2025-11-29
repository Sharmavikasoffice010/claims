
import { useState, useEffect, useCallback } from "react";
import * as api from "../../src/api/claimsRefApi";
import axios from "axios";
//import { saveAs } from "file-saver"; 

export default function useClaimsRef() {
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  // UI state helpers
  const [searchQuery, setSearchQuery] = useState("");
  const [filterState, setFilterState] = useState("all"); // all | active | inactive
  const [rowsPerPage, setRowsPerPage] = useState(8);
  const [currentPage, setCurrentPage] = useState(1);
  const [sortState, setSortState] = useState({ key: null, dir: 1 });

  // fetch all categories
  const fetchAll = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      // optional: use cancel token
      const source = axios.CancelToken.source();
      const res = await api.getAllCategories(source.token);
      // Backend returns DTO array; ensure normalized field names
      const data =
        res.data?.map((r) => ({
          categoryCode: r.categoryCode,
          categoryName: r.categoryName,
          description: r.description,
          createdOn: r.createdOn,
          updatedOn: r.updatedOn,
          isActive: !!r.isActive,
        })) || [];
      setCategories(data);
      setLoading(false);
      source.cancel();
    } catch (err) {
      // fallback: keep empty or preserve previous (but show error)
      setLoading(false);
      setError(err);
      console.error("Fetch categories error", err);
    }
  }, []);

  useEffect(() => {
    fetchAll();
  }, [fetchAll]);

  // CRUD wrappers
  const create = async (payload) => {
    // payload must have fields conforming to DTO
    try {
      const res = await api.createCategory(payload);
      // server returns created data — refresh list
      await fetchAll();
      return res.data;
    } catch (err) {
      throw err;
    }
  };

  const update = async (categoryCode, payload) => {
    try {
      const res = await api.updateCategory(categoryCode, payload);
      await fetchAll();
      return res.data;
    } catch (err) {
      throw err;
    }
  };

  const remove = async (categoryCode) => {
    try {
      const res = await api.deleteCategory(categoryCode);
      await fetchAll();
      return res.data;
    } catch (err) {
      throw err;
    }
  };

  // client-side search/filter/sort/pagination helpers
  const getFiltered = () => {
    let list = [...categories];
    if (searchQuery) {
      const q = searchQuery.toLowerCase();
      list = list.filter(
        (c) =>
          (c.categoryCode || "").toLowerCase().includes(q) ||
          (c.categoryName || "").toLowerCase().includes(q) ||
          (c.description || "").toLowerCase().includes(q)
      );
    }
    if (filterState === "active") list = list.filter((c) => c.isActive);
    if (filterState === "inactive") list = list.filter((c) => !c.isActive);

    // sort
    if (sortState.key) {
      list.sort((a, b) => {
        let va = a[sortState.key] ?? "";
        let vb = b[sortState.key] ?? "";
        if (typeof va === "string") va = va.toLowerCase();
        if (typeof vb === "string") vb = vb.toLowerCase();
        if (va < vb) return -1 * sortState.dir;
        if (va > vb) return 1 * sortState.dir;
        return 0;
      });
    }
    return list;
  };

  const getPage = () => {
    const list = getFiltered();
    const total = list.length;
    const totalPages = Math.max(1, Math.ceil(total / rowsPerPage));
    const page = Math.min(currentPage, totalPages);
    const start = (page - 1) * rowsPerPage;
    const pageData = list.slice(start, start + rowsPerPage);
    return { pageData, total, totalPages, start };
  };

  // Excel export (simple)
  const exportJson = () => {
    const dataStr =
      "data:text/json;charset=utf-8," +
      encodeURIComponent(JSON.stringify(categories, null, 2));
    const dl = document.createElement("a");
    dl.setAttribute("href", dataStr);
    dl.setAttribute("download", "categories.json");
    document.body.appendChild(dl);
    dl.click();
    dl.remove();
  };

  const exportExcel = (XLSX) => {
    if (!XLSX) {
      console.warn("XLSX not provided to exportExcel");
      exportJson();
      return;
    }
    const wsData = categories.map((c) => ({
      CategoryCode: c.categoryCode,
      CategoryName: c.categoryName,
      Description: c.description,
      CreatedOn: c.createdOn,
      UpdatedOn: c.updatedOn,
      IsActive: c.isActive,
    }));
    const wb = XLSX.utils.book_new();
    const ws = XLSX.utils.json_to_sheet(wsData);
    XLSX.utils.book_append_sheet(wb, ws, "Categories");
    XLSX.writeFile(wb, "categories_export.xlsx");
  };

  return {
    // data + actions
    categories,
    loading,
    error,
    fetchAll,
    create,
    update,
    remove,

    // ui state + setters
    searchQuery,
    setSearchQuery,
    filterState,
    setFilterState,
    rowsPerPage,
    setRowsPerPage,
    currentPage,
    setCurrentPage,
    sortState,
    setSortState,

    // helpers
    getFiltered,
    getPage,
    exportJson,
    exportExcel,
  };
}
