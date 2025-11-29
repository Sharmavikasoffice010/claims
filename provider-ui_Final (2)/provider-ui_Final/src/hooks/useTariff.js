// src/hooks/useTariff.js
import { useState, useEffect } from "react";
import {
  getAllTariffs,
  createTariff,
  addMasterToCategory,
  updateTariffMaster,
  deleteTariffMaster,
  deleteTariff,
} from "../api/tariffApi";

export const useTariff = () => {
  const [allCategories, setAllCategories] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [searchTerm, setSearchTerm] = useState("");
  const [selectedCat, setSelectedCat] = useState("all");

  const [showAddCat, setShowAddCat] = useState(false);
  const [showAddProc, setShowAddProc] = useState(false);
  const [showEditProc, setShowEditProc] = useState(false);
  const [showDetail, setShowDetail] = useState(false);
  const [showSaved, setShowSaved] = useState(false);

  const [currentCat, setCurrentCat] = useState(null);
  const [currentProc, setCurrentProc] = useState(null);

  const [saved, setSaved] = useState(
    JSON.parse(localStorage.getItem("meditariff_saved") || "[]")
  );

  const refresh = async () => {
    setLoading(true);
    try {
      const res = await getAllTariffs();
      console.log("RAW API RESPONSE:", res.data);

      const normalized = Array.isArray(res.data)
        ? res.data.map((cat) => ({
            ...cat,
            id: cat.id,
            categoryCode: cat.categoryCode,
            categoryName: cat.categoryName,
            tariffMasters: Array.isArray(cat.tariffMasters)
              ? cat.tariffMasters.map((m) => ({
                  ...m,
                  id: m.id,
                  procedureCode: m.procedureCode,
                  procedureDesc: m.procedureDesc,
                  defaultCurrency: m.defaultCurrency || "USD",
                  tariffRateDTO: m.tariffRateDTO || {},
                  providerTariffOverrideDTO:
                    m.tariffRateDTO?.providerTariffOverrideDTO || null,
                }))
              : [],
          }))
        : [];

      console.log("NORMALIZED DATA:", normalized);
      setAllCategories(normalized);
      setError(null);
    } catch (err) {
      console.error("getAllTariffs Error:", err);
      setError(
        "Failed to load: " + (err.response?.data?.message || err.message)
      );
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    refresh();
  }, []);

  const filteredCategories = allCategories.filter((cat) => {
    if (selectedCat !== "all" && cat.categoryCode !== selectedCat) return false;
    const term = searchTerm.toLowerCase();
    return (
      cat.categoryName.toLowerCase().includes(term) ||
      cat.categoryCode.toLowerCase().includes(term) ||
      cat.tariffMasters.some(
        (p) =>
          p.procedureDesc.toLowerCase().includes(term) ||
          p.procedureCode.toLowerCase().includes(term)
      )
    );
  });

  const addToSaved = (proc) => {
    if (saved.some((s) => s.id === proc.id)) return;
    const newSaved = [...saved, proc];
    setSaved(newSaved);
    localStorage.setItem("meditariff_saved", JSON.stringify(newSaved));
  };

  const removeFromSaved = (id) => {
    const newSaved = saved.filter((s) => s.id !== id);
    setSaved(newSaved);
    localStorage.setItem("meditariff_saved", JSON.stringify(newSaved));
  };

  return {
    allCategories,
    filteredCategories,
    loading,
    error,
    searchTerm,
    setSearchTerm,
    selectedCat,
    setSelectedCat,
    showAddCat,
    setShowAddCat,
    showAddProc,
    setShowAddProc,
    showEditProc,
    setShowEditProc,
    showDetail,
    setShowDetail,
    showSaved,
    setShowSaved,
    currentCat,
    setCurrentCat,
    currentProc,
    setCurrentProc,
    saved,
    addToSaved,
    removeFromSaved,
    refresh,
  };
};
