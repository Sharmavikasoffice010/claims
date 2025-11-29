import React, { useEffect, useState } from "react";
import { getAllProviders, deleteProvider } from "../../api/providerApi";
import AddProvider from "./AddProvider";
import UpdateProvider from "./UpdateProvider";
import { useLocation } from "react-router-dom";

const ProviderList = () => {
  const [providers, setProviders] = useState([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState("");
  const [currentPage, setCurrentPage] = useState(1);
  const [rowsPerPage, setRowsPerPage] = useState(10);
  const [showPopup, setShowPopup] = useState(false);
  const [providerToDelete, setProviderToDelete] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [formType, setFormType] = useState(null);
  const [selectedProvider, setSelectedProvider] = useState(null);
  const location = useLocation();

  useEffect(() => {
    fetchProviders();
  }, [currentPage, rowsPerPage]);

  const fetchProviders = async () => {
    try {
      setLoading(true);
      const res = await getAllProviders();
      setProviders(res.data || []);
    } catch (err) {
      console.error("Error fetching providers:", err);
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = (providerId) => {
    setProviderToDelete(providerId);
    setShowPopup(true);
  };

  const confirmDelete = async () => {
    try {
      if (providerToDelete) {
        await deleteProvider(providerToDelete);
        setProviders((prev) =>
          prev.filter((p) => p.providerId !== providerToDelete)
        );
        alert("✅ Provider deleted successfully");
      }
    } catch (err) {
      alert("❌ Failed to delete provider");
    } finally {
      setShowPopup(false);
    }
  };

  const handleAdd = () => {
    setFormType("add");
    setShowForm(true);
  };

  const handleUpdate = (provider) => {
    setSelectedProvider(provider);
    setFormType("update");
    setShowForm(true);
  };

  const handleFormClose = () => {
    setShowForm(false);
    setSelectedProvider(null);
    fetchProviders();
  };

  const filtered = providers.filter((p) => {
    const term = search.toLowerCase();
    return (
      p.providerName.toLowerCase().includes(term) ||
      p.specialty.toLowerCase().includes(term) ||
      p.email.toLowerCase().includes(term)
    );
  });

  const totalPages = Math.ceil(filtered.length / rowsPerPage);
  const startIndex = (currentPage - 1) * rowsPerPage;
  const currentRecords = filtered.slice(startIndex, startIndex + rowsPerPage);

  return (
    <div className="provider-page">
      <div className="header">
        <h1>Provider Management</h1>
        <div className="header-actions">
          <input
            type="text"
            placeholder="Search by name, specialty, or email..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
          <button onClick={handleAdd} className="btn primary">
            + Add Provider
          </button>
        </div>
      </div>

      {loading ? (
        <div className="loader">
          <div className="spinner"></div>
          <p>Loading providers...</p>
        </div>
      ) : filtered.length === 0 ? (
        <div className="empty-state">
          <img
            src="https://cdn-icons-png.flaticon.com/512/4076/4076549.png"
            alt="no data"
          />
          <h3>No Providers Found</h3>
          <p>Try adjusting your search or add a new provider.</p>
          <button className="btn primary" onClick={handleAdd}>
            + Add New Provider
          </button>
        </div>
      ) : (
        <div className="table-container">
          <table className="provider-table">
            <thead>
              <tr>
                <th>Name</th>
                <th>Specialty</th>
                <th>Email</th>
                <th>Address</th>
                <th className="center">Actions</th>
              </tr>
            </thead>
            <tbody>
              {currentRecords.map((p) => (
                <tr key={p.providerId}>
                  <td data-label="Name">{p.providerName}</td>
                  <td data-label="Specialty">{p.specialty}</td>
                  <td data-label="Email">{p.email}</td>
                  <td data-label="Address">
                    {p.address
                      ? `${p.address.street}, ${p.address.city}, ${p.address.state} ${p.address.zipCode}`
                      : "N/A"}
                  </td>
                  <td data-label="Actions" className="center">
                    <button
                      className="btn warning"
                      onClick={() => handleUpdate(p)}
                    >
                      Edit
                    </button>
                    <button
                      className="btn danger"
                      onClick={() => handleDelete(p.providerId)}
                    >
                      Delete
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {!loading && filtered.length > 0 && (
        <div className="pagination">
          <div className="rows-control">
            <label>
              Rows per page:
              <select
                value={rowsPerPage}
                onChange={(e) => setRowsPerPage(parseInt(e.target.value))}
              >
                {[5, 10, 15, 20].map((n) => (
                  <option key={n} value={n}>
                    {n}
                  </option>
                ))}
              </select>
            </label>
          </div>

          <div className="page-buttons">
            {Array.from({ length: totalPages }, (_, i) => i + 1).map((n) => (
              <button
                key={n}
                onClick={() => setCurrentPage(n)}
                className={`page-btn ${currentPage === n ? "active" : ""}`}
              >
                {n}
              </button>
            ))}
          </div>
        </div>
      )}

      {showPopup && (
        <div className="modal-overlay">
          <div className="modal">
            <h3>Confirm Deletion</h3>
            <p>Are you sure you want to delete this provider?</p>
            <div className="modal-actions">
              <button className="btn danger" onClick={confirmDelete}>
                Yes, Delete
              </button>
              <button
                className="btn neutral"
                onClick={() => setShowPopup(false)}
              >
                Cancel
              </button>
            </div>
          </div>
        </div>
      )}

      {showForm && (
        <div className="modal-overlay">
          <div className="modal large">
            <button className="close-btn" onClick={handleFormClose}>
              ✖
            </button>
            {formType === "add" ? (
              <AddProvider onClose={handleFormClose} />
            ) : (
              <UpdateProvider
                provider={selectedProvider}
                onClose={handleFormClose}
              />
            )}
          </div>
        </div>
      )}
    </div>
  );
};

export default ProviderList;
