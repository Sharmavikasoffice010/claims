import React, { useState } from "react";
import { createProvider } from "../../api/providerApi";

const AddProvider = ({ onClose }) => {
  const [form, setForm] = useState({
    providerId: "",
    npi: "",
    providerName: "",
    specialty: "",
    isInNetwork: true,
    credentialingStatus: "",
    contactNumber: "",
    email: "",
    address: { street: "", city: "", state: "", zipCode: "" },
  });

  const [errors, setErrors] = useState({});

  const validateForm = () => {
    const newErrors = {};
    if (!form.providerId.trim())
      newErrors.providerId = "Provider ID is required";
    if (!form.npi.trim()) newErrors.npi = "NPI is required";
    if (!form.providerName.trim()) newErrors.providerName = "Name is required";
    if (!form.specialty.trim()) newErrors.specialty = "Specialty is required";
    if (!form.credentialingStatus.trim())
      newErrors.credentialingStatus = "Credentialing Status is required";
    if (!form.contactNumber.trim())
      newErrors.contactNumber = "Contact Number is required";
    if (!form.email.trim()) newErrors.email = "Email is required";
    else if (!/^\S+@\S+\.\S+$/.test(form.email))
      newErrors.email = "Email is invalid";
    if (!form.address.street.trim()) newErrors.street = "Street is required";
    if (!form.address.city.trim()) newErrors.city = "City is required";
    if (!form.address.state.trim()) newErrors.state = "State is required";
    if (!form.address.zipCode.trim())
      newErrors.zipCode = "Zip Code is required";

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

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

    setErrors((prev) => ({ ...prev, [name]: "" }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    if (validateForm()) {
      createProvider(form)
        .then(() => {
          alert("Created successfully");
          onClose();
        })
        .catch((err) => {
          console.error(err);
          alert("Error creating");
        });
    }
  };

  return (
    <div className="form-popup add-form">
      <h3>Add Provider</h3>
      <form onSubmit={handleSubmit} noValidate>
        {[
          { name: "providerId", placeholder: "Provider ID" },
          { name: "npi", placeholder: "NPI" },
          { name: "providerName", placeholder: "Name" },
          { name: "specialty", placeholder: "Specialty" },
          { name: "contactNumber", placeholder: "Contact Number" },
          { name: "email", placeholder: "Email", type: "email" },
        ].map(({ name, placeholder, type = "text" }) => (
          <div className="input-group" key={name}>
            <input
              name={name}
              placeholder={placeholder}
              value={form[name]}
              type={type}
              onChange={handleChange}
              className={errors[name] ? "error" : ""}
              autoComplete="off"
            />
            {errors[name] && (
              <span className="error-message">{errors[name]}</span>
            )}
          </div>
        ))}

        {/* Dropdown for Credentialing Status */}
        <div className="input-group">
          <select
            name="credentialingStatus"
            value={form.credentialingStatus}
            onChange={handleChange}
            className={errors.credentialingStatus ? "error" : ""}
          >
            <option value="">Select Credentialing Status</option>
            <option value="Active">Active</option>
            <option value="Inactive">Inactive</option>
          </select>
          {errors.credentialingStatus && (
            <span className="error-message">{errors.credentialingStatus}</span>
          )}
        </div>

        <div className="address-section">
          <h4>Address</h4>
          {["street", "city", "state", "zipCode"].map((field) => (
            <div className="input-group" key={field}>
              <input
                name={field}
                placeholder={field.charAt(0).toUpperCase() + field.slice(1)}
                value={form.address[field]}
                onChange={handleChange}
                className={errors[field] ? "error" : ""}
                autoComplete="off"
              />
              {errors[field] && (
                <span className="error-message">{errors[field]}</span>
              )}
            </div>
          ))}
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
          <button type="submit" className="btn primary-btn">
            Create
          </button>
          <button type="button" className="btn cancel-btn" onClick={onClose}>
            Cancel
          </button>
        </div>
      </form>
    </div>
  );
};

export default AddProvider;
