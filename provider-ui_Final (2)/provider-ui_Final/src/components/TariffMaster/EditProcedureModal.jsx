// src/components/TariffMaster/EditProcedureModal.jsx
import React, { useState, useEffect } from "react";
import Modal from "react-modal";
import { updateTariffMaster } from "../../api/tariffApi";

Modal.setAppElement("#root");

const EditProcedureModal = ({ isOpen, onClose, proc, onSuccess }) => {
  const [formData, setFormData] = useState({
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

  useEffect(() => {
    if (proc) {
      const tariff = proc.tariffRateDTO;
      const override = tariff?.providerTariffOverrideDTO;

      setFormData({
        procedureCode: proc.procedureCode || "",
        procedureDesc: proc.procedureDesc || "",
        currency: tariff?.currency || "USD",
        rate: tariff?.rate || "",
        effectiveFrom: tariff?.effectiveFrom?.split("T")[0] || "",
        effectiveTo: tariff?.effectiveTo?.split("T")[0] || "",
        overriddenRate: override?.overriddenRate || "",
        patientType: override?.patientType || "",
        locationCode: override?.locationCode || "",
        overrideFrom: override?.effectiveFrom?.split("T")[0] || "",
        overrideTo: override?.effectiveTo?.split("T")[0] || "",
      });
    }
  }, [proc]);

  const handleChange = (e) => {
    const { name, value } = e.target;

    // Prevent invalid date selection
    if (
      name === "effectiveTo" &&
      formData.effectiveFrom &&
      value < formData.effectiveFrom
    ) {
      alert("Valid Until cannot be earlier than Valid From.");
      return;
    }
    if (
      name === "overrideTo" &&
      formData.overrideFrom &&
      value < formData.overrideFrom
    ) {
      alert("Override Valid Until cannot be earlier than Override Valid From.");
      return;
    }

    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (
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
        id: proc.id,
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
      };

      console.log("Edit Procedure Payload:", JSON.stringify(payload, null, 2));
      await updateTariffMaster(proc.id, payload);
      onSuccess();
      onClose();
      alert("Procedure updated successfully!");
    } catch (err) {
      console.error("Update Error:", err.response?.data || err);
      alert("Update failed: " + (err.response?.data?.title || err.message));
    }
  };

  if (!proc) return null;

  return (
    <Modal
      isOpen={isOpen}
      onRequestClose={onClose}
      className="bg-white rounded-2xl shadow-2xl border border-gray-100 w-full max-w-3xl max-h-[90vh] overflow-y-auto"
      overlayClassName="fixed inset-0 bg-black/50 backdrop-blur-sm flex items-center justify-center p-6 z-50"
      style={{
        content: { padding: "32px 36px", borderRadius: "16px" },
      }}
    >
      <form
        onSubmit={handleSubmit}
        style={{ display: "flex", flexDirection: "column", gap: "28px" }}
      >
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
          <h3 style={{ fontSize: "20px", fontWeight: "600", color: "#1f2937" }}>
            Edit Procedure
          </h3>
          <button
            type="button"
            onClick={onClose}
            style={{
              fontSize: "26px",
              color: "#9ca3af",
              fontWeight: "300",
              cursor: "pointer",
              lineHeight: "1",
            }}
            onMouseEnter={(e) => (e.target.style.color = "#374151")}
            onMouseLeave={(e) => (e.target.style.color = "#9ca3af")}
          >
            ×
          </button>
        </div>

        {/* MAIN FIELDS */}
        <div
          style={{
            display: "grid",
            gridTemplateColumns: "1fr 1fr",
            gap: "22px",
          }}
        >
          {[
            ["procedureCode", "Procedure Code *", "SURG001"],
            ["procedureDesc", "Procedure Description *", "Appendectomy"],
          ].map(([name, label, placeholder]) => (
            <div key={name}>
              <label
                style={{
                  fontSize: "13px",
                  fontWeight: "500",
                  color: "#374151",
                  marginBottom: "6px",
                  display: "block",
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

          {/* Currency */}
          <div>
            <label
              style={{
                fontSize: "13px",
                fontWeight: "500",
                color: "#374151",
                marginBottom: "6px",
                display: "block",
              }}
            >
              Currency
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
            <label
              style={{
                fontSize: "13px",
                fontWeight: "500",
                color: "#374151",
                marginBottom: "6px",
                display: "block",
              }}
            >
              Rate *
            </label>
            <input
              type="number"
              name="rate"
              value={formData.rate}
              onChange={handleChange}
              placeholder="1500"
              step="0.01"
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

          {/* Date fields */}
          <div>
            <label
              style={{
                fontSize: "13px",
                fontWeight: "500",
                color: "#374151",
                marginBottom: "6px",
                display: "block",
              }}
            >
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
          <div>
            <label
              style={{
                fontSize: "13px",
                fontWeight: "500",
                color: "#374151",
                marginBottom: "6px",
                display: "block",
              }}
            >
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

        {/* OVERRIDE SECTION */}
        <div
          style={{
            backgroundColor: "#fffbea",
            border: "1px solid #fde68a",
            borderRadius: "12px",
            padding: "22px 24px",
            marginTop: "6px",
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

          <div
            style={{
              display: "grid",
              gridTemplateColumns: "1fr 1fr",
              gap: "22px",
            }}
          >
            {/* Override Rate */}
            <div>
              <label
                style={{
                  fontSize: "13px",
                  fontWeight: "500",
                  color: "#78350f",
                  marginBottom: "6px",
                  display: "block",
                }}
              >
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

            {/* Override Currency */}
            <div>
              <label
                style={{
                  fontSize: "13px",
                  fontWeight: "500",
                  color: "#78350f",
                  marginBottom: "6px",
                  display: "block",
                }}
              >
                Currency
              </label>
              <select
                name="overrideCurrency"
                value="USD"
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
                <option>USD</option>
              </select>
            </div>

            {/* Patient Type */}
            <div>
              <label
                style={{
                  fontSize: "13px",
                  fontWeight: "500",
                  color: "#78350f",
                  marginBottom: "6px",
                  display: "block",
                }}
              >
                Patient Type
              </label>
              <input
                type="text"
                name="patientType"
                value={formData.patientType}
                onChange={handleChange}
                placeholder="Inpatient"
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

            {/* Location Code */}
            <div>
              <label
                style={{
                  fontSize: "13px",
                  fontWeight: "500",
                  color: "#78350f",
                  marginBottom: "6px",
                  display: "block",
                }}
              >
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

            {/* Override Valid Dates */}
            <div>
              <label
                style={{
                  fontSize: "13px",
                  fontWeight: "500",
                  color: "#78350f",
                  marginBottom: "6px",
                  display: "block",
                }}
              >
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

            <div>
              <label
                style={{
                  fontSize: "13px",
                  fontWeight: "500",
                  color: "#78350f",
                  marginBottom: "6px",
                  display: "block",
                }}
              >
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
        <div
          style={{
            display: "flex",
            justifyContent: "flex-end",
            gap: "16px",
            paddingTop: "12px",
            borderTop: "1px solid #e5e7eb",
          }}
        >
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
            Update Procedure
          </button>
        </div>
      </form>
    </Modal>
  );
};

export default EditProcedureModal;
