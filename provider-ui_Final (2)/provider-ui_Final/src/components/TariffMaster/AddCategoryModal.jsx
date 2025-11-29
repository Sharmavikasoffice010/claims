import React, { useState } from "react";
import Modal from "react-modal";
import { createTariff } from "../../api/tariffApi";

Modal.setAppElement("#root");

const PATIENT_TYPES = [
  "Outpatient",
  "Inpatient",
  "Emergency",
  "Day Care",
  "Observation",
  "Newborn",
  "Pediatric",
  "Maternity",
];

const AddCategoryModal = ({ isOpen, onClose, onSuccess }) => {
  const [formData, setFormData] = useState({
    categoryCode: "",
    categoryName: "",
    procedureCode: "",
    procedureDesc: "",
    currency: "USD",
    rate: "",
    effectiveFrom: "",
    effectiveTo: "",
    overriddenRate: "",
    patientType: "",
    locationCode: "",
    overrideFrom: "",
    overrideTo: "",
  });

  // Update field
  const handleChange = (e) => {
    const { name, value } = e.target;

    // Validation for validUntil fields
    if (name === "effectiveTo" && formData.effectiveFrom && value < formData.effectiveFrom) {
      alert("Valid Until cannot be earlier than Valid From.");
      return;
    }

    if (name === "overrideTo" && formData.overrideFrom && value < formData.overrideFrom) {
      alert("Override Valid Until cannot be earlier than Override Valid From.");
      return;
    }

    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  // Submit form
  const handleSubmit = async (e) => {
    e.preventDefault();

    if (
      !formData.categoryCode ||
      !formData.categoryName ||
      !formData.procedureCode ||
      !formData.procedureDesc ||
      !formData.rate ||
      !formData.effectiveFrom ||
      !formData.effectiveTo
    ) {
      alert("Please fill all required fields.");
      return;
    }

    try {
      const payload = {
        categoryCode: formData.categoryCode.trim(),
        categoryName: formData.categoryName.trim(),
        tariffMasters: [
          {
            procedureCode: formData.procedureCode.trim(),
            procedureDesc: formData.procedureDesc.trim(),
            defaultCurrency: formData.currency,
            tariffRateDTO: {
              rate: parseFloat(formData.rate),
              currency: formData.currency,
              effectiveFrom: formData.effectiveFrom + "T00:00:00Z",
              effectiveTo: formData.effectiveTo + "T23:59:59Z",
              providerTariffOverrideDTO: formData.overriddenRate
                ? {
                    overriddenRate: parseFloat(formData.overriddenRate),
                    currency: formData.currency,
                    patientType: formData.patientType || null,
                    locationCode: formData.locationCode || null,
                    effectiveFrom: formData.overrideFrom
                      ? formData.overrideFrom + "T00:00:00Z"
                      : null,
                    effectiveTo: formData.overrideTo
                      ? formData.overrideTo + "T23:59:59Z"
                      : null,
                  }
                : null,
            },
          },
        ],
      };

      const response = await createTariff(payload);
      console.log("API Success:", response.data);

      onSuccess();
      onClose();
      alert("Category saved successfully!");
    } catch (err) {
      console.error("API Error:", err.response?.data || err);
      alert("Failed: " + (err.response?.data?.title || err.message));
    }
  };

  return (
    <Modal
      isOpen={isOpen}
      onRequestClose={onClose}
      className="bg-white rounded-2xl shadow-2xl border border-gray-100 w-full max-w-4xl max-h-[90vh] overflow-y-auto"
      overlayClassName="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center p-6 z-50"
      style={{
        content: { padding: "35px 40px", margin: "auto", borderRadius: "16px" },
      }}
    >
      <form onSubmit={handleSubmit} style={{ display: "flex", flexDirection: "column", gap: "28px" }}>
        {/* HEADER */}
        <div
          style={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "center",
            borderBottom: "1px solid #e5e7eb",
            paddingBottom: "10px",
          }}
        >
          <h3 style={{ fontSize: "22px", fontWeight: "600", color: "#1f2937" }}>Add New Category</h3>
          <button
            type="button"
            onClick={onClose}
            style={{ fontSize: "28px", color: "#9ca3af", cursor: "pointer", fontWeight: "300", lineHeight: "1" }}
            onMouseEnter={(e) => (e.target.style.color = "#374151")}
            onMouseLeave={(e) => (e.target.style.color = "#9ca3af")}
          >
            ×
          </button>
        </div>

        {/* CATEGORY SECTION */}
        <div style={{ display: "grid", gridTemplateColumns: "1fr 1fr", gap: "22px" }}>
          {[
            ["categoryCode", "Category Code *", "SURG"],
            ["categoryName", "Category Name *", "Surgery Procedures"],
          ].map(([name, label, placeholder]) => (
            <div key={name}>
              <label
                style={{
                  display: "block",
                  fontSize: "13px",
                  fontWeight: "500",
                  color: "#374151",
                  marginBottom: "6px",
                }}
              >
                {label}
              </label>
              <input
                type="text"
                name={name}
                value={formData[name]}
                onChange={handleChange}
                placeholder={placeholder}
                required
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #d1d5db",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              />
            </div>
          ))}
        </div>

        {/* PROCEDURE SECTION */}
        <div style={{ marginTop: "5px" }}>
          <p
            style={{
              fontSize: "15px",
              fontWeight: "600",
              color: "#1f2937",
              borderBottom: "1px solid #e5e7eb",
              paddingBottom: "6px",
              marginBottom: "18px",
            }}
          >
            First Procedure (Required)
          </p>
          <div style={{ display: "grid", gridTemplateColumns: "1fr 1fr", gap: "22px" }}>
            {/* Procedure Code */}
            <div>
              <label style={{ fontSize: "13px", fontWeight: "500", color: "#374151", marginBottom: "6px", display: "block" }}>
                Procedure Code *
              </label>
              <input
                type="text"
                name="procedureCode"
                value={formData.procedureCode}
                onChange={handleChange}
                placeholder="SURG001"
                required
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #d1d5db",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              />
            </div>

            {/* Procedure Desc */}
            <div>
              <label style={{ fontSize: "13px", fontWeight: "500", color: "#374151", marginBottom: "6px", display: "block" }}>
                Procedure Desc *
              </label>
              <input
                type="text"
                name="procedureDesc"
                value={formData.procedureDesc}
                onChange={handleChange}
                placeholder="Appendectomy"
                required
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #d1d5db",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              />
            </div>

            {/* Currency */}
            <div>
              <label style={{ fontSize: "13px", fontWeight: "500", color: "#374151", marginBottom: "6px", display: "block" }}>
                Default Currency *
              </label>
              <select
                name="currency"
                value={formData.currency}
                onChange={handleChange}
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #d1d5db",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              >
                <option>USD</option>
                <option>INR</option>
                <option>EUR</option>
              </select>
            </div>

            {/* Rate */}
            <div>
              <label style={{ fontSize: "13px", fontWeight: "500", color: "#374151", marginBottom: "6px", display: "block" }}>
                Rate *
              </label>
              <input
                type="number"
                name="rate"
                value={formData.rate}
                onChange={handleChange}
                placeholder="1500"
                step="0.01"
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #d1d5db",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              />
            </div>

            {/* Valid From */}
            <div>
              <label style={{ fontSize: "13px", fontWeight: "500", color: "#374151", marginBottom: "6px", display: "block" }}>
                Valid From *
              </label>
              <input
                type="date"
                name="effectiveFrom"
                value={formData.effectiveFrom}
                onChange={handleChange}
                required
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #d1d5db",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              />
            </div>

            {/* Valid Until */}
            <div>
              <label style={{ fontSize: "13px", fontWeight: "500", color: "#374151", marginBottom: "6px", display: "block" }}>
                Valid Until *
              </label>
              <input
                type="date"
                name="effectiveTo"
                value={formData.effectiveTo}
                onChange={handleChange}
                required
                min={formData.effectiveFrom}
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #d1d5db",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              />
            </div>
          </div>
        </div>

        {/* OVERRIDE SECTION */}
        <div
          style={{
            backgroundColor: "#fffbea",
            border: "1px solid #fde68a",
            borderRadius: "12px",
            padding: "22px 24px",
            boxShadow: "inset 0 1px 2px rgba(0,0,0,0.05)",
          }}
        >
          <p
            style={{
              fontSize: "15px",
              fontWeight: "600",
              color: "#92400e",
              borderBottom: "1px solid #fcd34d",
              paddingBottom: "6px",
              marginBottom: "20px",
            }}
          >
            Override (Optional)
          </p>
          <div style={{ display: "grid", gridTemplateColumns: "1fr 1fr", gap: "22px" }}>
            {/* Override Rate */}
            <div>
              <label style={{ fontSize: "13px", fontWeight: "500", color: "#78350f", marginBottom: "6px", display: "block" }}>
                Override Rate
              </label>
              <input
                type="number"
                name="overriddenRate"
                value={formData.overriddenRate}
                onChange={handleChange}
                placeholder="1400"
                step="0.01"
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #fcd34d",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              />
            </div>

            {/* Patient Type */}
            <div>
              <label style={{ fontSize: "13px", fontWeight: "500", color: "#78350f", marginBottom: "6px", display: "block" }}>
                Patient Type
              </label>
              <select
                name="patientType"
                value={formData.patientType}
                onChange={handleChange}
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #fcd34d",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              >
                <option value="">Select</option>
                {PATIENT_TYPES.map((t) => (
                  <option key={t}>{t}</option>
                ))}
              </select>
            </div>

            {/* Location Code */}
            <div>
              <label style={{ fontSize: "13px", fontWeight: "500", color: "#78350f", marginBottom: "6px", display: "block" }}>
                Location Code
              </label>
              <input
                type="text"
                name="locationCode"
                value={formData.locationCode}
                onChange={handleChange}
                placeholder="HSP001"
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #fcd34d",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              />
            </div>

            {/* Override Valid From */}
            <div>
              <label style={{ fontSize: "13px", fontWeight: "500", color: "#78350f", marginBottom: "6px", display: "block" }}>
                Valid From
              </label>
              <input
                type="date"
                name="overrideFrom"
                value={formData.overrideFrom}
                onChange={handleChange}
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #fcd34d",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              />
            </div>

            {/* Override Valid Until */}
            <div>
              <label style={{ fontSize: "13px", fontWeight: "500", color: "#78350f", marginBottom: "6px", display: "block" }}>
                Valid Until
              </label>
              <input
                type="date"
                name="overrideTo"
                value={formData.overrideTo}
                onChange={handleChange}
                min={formData.overrideFrom}
                style={{
                  width: "100%",
                  padding: "10px 14px",
                  border: "1px solid #fcd34d",
                  borderRadius: "10px",
                  fontSize: "14px",
                  fontWeight: "500",
                  backgroundColor: "#fff",
                }}
              />
            </div>
          </div>
        </div>

        {/* BUTTONS */}
        <div style={{ display: "flex", justifyContent: "flex-end", gap: "16px", paddingTop: "14px", borderTop: "1px solid #e5e7eb" }}>
          <button
            type="button"
            onClick={onClose}
            style={{
              padding: "10px 24px",
              border: "1px solid #d1d5db",
              borderRadius: "10px",
              backgroundColor: "#fff",
              color: "#374151",
              fontWeight: "500",
              cursor: "pointer",
            }}
          >
            Cancel
          </button>
          <button
            type="submit"
            style={{
              padding: "10px 28px",
              borderRadius: "10px",
              backgroundColor: "#16a34a",
              color: "#fff",
              fontWeight: "600",
              cursor: "pointer",
              boxShadow: "0 2px 6px rgba(0,0,0,0.1)",
            }}
          >
            Create Category
          </button>
        </div>
      </form>
    </Modal>
  );
};

export default AddCategoryModal;
