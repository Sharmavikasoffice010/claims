import React, { useState, useEffect } from "react";
import { updateProvider } from "../../api/providerApi";

const UpdateProvider = ({ provider, onClose }) => {
  const [form, setForm] = useState(null);

  useEffect(() => {
    if (provider) {
      setForm({
        providerId: provider.providerId,
        npi: provider.npi,
        providerName: provider.providerName,
        specialty: provider.specialty,
        isInNetwork: provider.isInNetwork,
        credentialingStatus: provider.credentialingStatus,
        contactNumber: provider.contactNumber,
        email: provider.email,
        address: {
          street: provider.address?.street || "",
          city: provider.address?.city || "",
          state: provider.address?.state || "",
          zipCode: provider.address?.zipCode || "",
        },
      });
    }
  }, [provider]);

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target;
    if (["street", "city", "state", "zipCode"].includes(name)) {
      setForm((prev) => ({
        ...prev,
        address: { ...prev.address, [name]: value },
      }));
    } else if (type === "checkbox") {
      setForm((prev) => ({ ...prev, [name]: checked }));
    } else {
      setForm((prev) => ({ ...prev, [name]: value }));
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!form) return;
    try {
      await updateProvider(form);
      alert("✅ Updated successfully!");
      onClose();
    } catch (err) {
      console.error(err);
      alert("❌ Error updating provider");
    }
  };

  if (!form) return <div>Loading...</div>;

  return (
    <div className="form-popup update-form">
      <h3>Update Provider</h3>

      <form onSubmit={handleSubmit}>
        <div className="form-group">
          <label>Provider ID</label>
          <input name="providerId" value={form.providerId} readOnly />
        </div>

        <div className="form-group">
          <label>NPI</label>
          <input name="npi" value={form.npi} onChange={handleChange} required />
        </div>

        <div className="form-group">
          <label>Name</label>
          <input
            name="providerName"
            value={form.providerName}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <label>Specialty</label>
          <input
            name="specialty"
            value={form.specialty}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <label>Credentialing Status</label>
          <input
            name="credentialingStatus"
            value={form.credentialingStatus}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <label>Contact Number</label>
          <input
            name="contactNumber"
            value={form.contactNumber}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <label>Email</label>
          <input
            name="email"
            type="email"
            value={form.email}
            onChange={handleChange}
            required
          />
        </div>

        <h4 className="form-section-title">Address</h4>

        <div className="form-group">
          <label>Street</label>
          <input
            name="street"
            value={form.address.street}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <label>City</label>
          <input
            name="city"
            value={form.address.city}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <label>State</label>
          <input
            name="state"
            value={form.address.state}
            onChange={handleChange}
            required
          />
        </div>

        <div className="form-group">
          <label>Zip Code</label>
          <input
            name="zipCode"
            value={form.address.zipCode}
            onChange={handleChange}
            required
          />
        </div>

        <label className="checkbox-label">
          <input
            name="isInNetwork"
            type="checkbox"
            checked={form.isInNetwork}
            onChange={handleChange}
          />
          Is In Network
        </label>

        <div className="form-actions">
          <button type="submit" className="btn-save">
            Update
          </button>
          <button type="button" className="btn-cancel" onClick={onClose}>
            Cancel
          </button>
        </div>
      </form>
    </div>
  );
};

export default UpdateProvider;
