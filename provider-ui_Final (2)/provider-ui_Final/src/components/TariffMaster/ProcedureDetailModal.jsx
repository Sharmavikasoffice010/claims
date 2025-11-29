import React from "react";
import Modal from "react-modal";
import { formatDate } from "../../utils/formatters";

Modal.setAppElement("#root");

const ProcedureDetailModal = ({ isOpen, onClose, proc, cat, saved, onSave }) => {
  if (!proc) return null;

  const baseRate = proc.tariffRateDTO?.rate ?? 0;
  const override = proc.tariffRateDTO?.providerTariffOverrideDTO;
  const currentRate = override?.overriddenRate ?? baseRate;
  const isOverridden = override?.overriddenRate != null;
  const isSaved = saved.some((s) => s.id === proc.id);

  return (
    <Modal
      isOpen={isOpen}
      onRequestClose={onClose}
      style={{
        overlay: {
          backgroundColor: "rgba(0,0,0,0.45)",
          backdropFilter: "blur(6px)",
          display: "flex",
          alignItems: "center",
          justifyContent: "center",
          padding: "20px",
          zIndex: "50",
        },
        content: {
          border: "1px solid #e5e7eb",
          borderRadius: "16px",
          padding: "28px 32px",
          width: "100%",
          maxWidth: "650px",
          maxHeight: "64vh",
          overflowY: "auto",
          margin: "auto",
          boxShadow: "0 10px 25px rgba(0,0,0,0.1)",
        },
      }}
    >
      {/* HEADER */}
      <div
        style={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "flex-start",
          borderBottom: "1px solid #e5e7eb",
          paddingBottom: "12px",
          marginBottom: "20px",
        }}
      >
        <div>
          <h3
            style={{
              fontSize: "18px",
              fontWeight: "600",
              color: "#111827",
              marginBottom: "4px",
              lineHeight: "1.4",
            }}
          >
            {proc.procedureDesc}
          </h3>
          <p style={{ fontSize: "13px", color: "#6b7280" }}>
            Code:{" "}
            <span
              style={{
                backgroundColor: "#f3f4f6",
                color: "#374151",
                padding: "1px 6px",
                borderRadius: "5px",
                fontSize: "12px",
                fontWeight: "600",
              }}
            >
              {proc.procedureCode}
            </span>
          </p>
        </div>
        <button
          onClick={onClose}
          style={{
            fontSize: "22px",
            color: "#9ca3af",
            cursor: "pointer",
            fontWeight: "300",
          }}
          onMouseEnter={(e) => (e.target.style.color = "#374151")}
          onMouseLeave={(e) => (e.target.style.color = "#9ca3af")}
        >
          ×
        </button>
      </div>

      {/* RATE SECTION */}
      <div
        style={{
          background: "linear-gradient(to right, #eff6ff, #ecfdf5)",
          border: "1px solid #e5e7eb",
          borderRadius: "12px",
          padding: "20px 24px",
          marginBottom: "24px",
        }}
      >
        <div
          style={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "flex-start",
            marginBottom: "12px",
          }}
        >
          <div>
            <div
              style={{
                display: "flex",
                alignItems: "center",
                gap: "6px",
                marginBottom: "6px",
              }}
            >
              <p
                style={{
                  color: "#374151",
                  fontSize: "12px",
                  fontWeight: "600",
                  letterSpacing: "0.03em",
                }}
              >
                Current Rate
              </p>
              {isOverridden && (
                <span
                  style={{
                    padding: "1px 7px",
                    backgroundColor: "#fef3c7",
                    color: "#92400e",
                    fontSize: "10px",
                    borderRadius: "999px",
                    fontWeight: "600",
                  }}
                >
                  Overridden
                </span>
              )}
            </div>
            <p
              style={{
                fontSize: "28px",
                fontWeight: "800",
                color: "#111827",
                margin: "0",
              }}
            >
              ${currentRate.toFixed(2)}
            </p>
          </div>

          <div style={{ textAlign: "right" }}>
            <p
              style={{
                fontSize: "11px",
                color: "#6b7280",
                fontWeight: "600",
                textTransform: "uppercase",
                marginBottom: "3px",
              }}
            >
              Base Rate
            </p>
            <p
              style={{
                fontSize: "15px",
                fontWeight: "600",
                color: "#374151",
                margin: "0",
              }}
            >
              ${baseRate.toFixed(2)}
            </p>
          </div>
        </div>

        {override?.patientType && (
          <div
            style={{
              marginTop: "10px",
              paddingTop: "8px",
              borderTop: "1px solid #e5e7eb",
            }}
          >
            <p
              style={{
                fontSize: "11px",
                color: "#6b7280",
                fontWeight: "600",
                textTransform: "uppercase",
                marginBottom: "3px",
              }}
            >
              Applies To
            </p>
            <p
              style={{
                fontSize: "14px",
                fontWeight: "600",
                color: "#1f2937",
              }}
            >
              {override.patientType}
            </p>
          </div>
        )}
      </div>

      {/* GRID INFO */}
      <div
        style={{
          display: "grid",
          gridTemplateColumns: "1fr 1fr",
          gap: "20px",
          marginBottom: "28px",
        }}
      >
        {[
          ["Location", override?.locationCode || "N/A"],
          ["Valid From", formatDate(proc.tariffRateDTO?.effectiveFrom)],
          ["Valid Until", formatDate(proc.tariffRateDTO?.effectiveTo)],
          ["Category", cat?.categoryName || "N/A"],
        ].map(([label, value]) => (
          <div
            key={label}
            style={{
              backgroundColor: "#f9fafb",
              border: "1px solid #e5e7eb",
              borderRadius: "10px",
              padding: "14px 16px",
            }}
          >
            <p
              style={{
                fontSize: "10px",
                textTransform: "uppercase",
                color: "#6b7280",
                fontWeight: "600",
                letterSpacing: "0.04em",
                marginBottom: "5px",
              }}
            >
              {label}
            </p>
            <p
              style={{
                fontSize: "13.5px",
                fontWeight: "600",
                color: "#111827",
                margin: "0",
              }}
            >
              {value}
            </p>
          </div>
        ))}
      </div>

      {/* SPECIAL NOTE */}
      {isOverridden && override.patientType && override.locationCode && (
        <div
          style={{
            backgroundColor: "#fefce8",
            border: "1px solid #fcd34d",
            borderRadius: "10px",
            padding: "12px 14px",
            marginBottom: "24px",
          }}
        >
          <p
            style={{
              fontSize: "13px",
              color: "#78350f",
              fontWeight: "500",
              lineHeight: "1.5",
            }}
          >
            💡 Special rate for{" "}
            <span style={{ fontWeight: "700", color: "#92400e" }}>
              {override.patientType}
            </span>{" "}
            patients at{" "}
            <span style={{ fontWeight: "700", color: "#92400e" }}>
              {override.locationCode}
            </span>
            .
          </p>
        </div>
      )}

      {/* BUTTONS */}
      <div
        style={{
          display: "flex",
          justifyContent: "flex-end",
          alignItems: "center",
          gap: "12px",
          borderTop: "1px solid #e5e7eb",
          paddingTop: "12px",
        }}
      >
        <button
          style={{
            padding: "8px 18px",
            border: "1px solid #d1d5db",
            borderRadius: "8px",
            backgroundColor: "#fff",
            color: "#374151",
            fontWeight: "500",
            cursor: "pointer",
            fontSize: "13px",
          }}
        >
          <i className="fas fa-share-alt" style={{ marginRight: "6px" }}></i>
          Share
        </button>

        <button
          onClick={() => {
            onSave(proc);
            alert("Saved to your list!");
          }}
          disabled={isSaved}
          style={{
            padding: "8px 22px",
            borderRadius: "8px",
            backgroundColor: isSaved ? "#e5e7eb" : "#16a34a",
            color: isSaved ? "#6b7280" : "#fff",
            fontWeight: "600",
            cursor: isSaved ? "not-allowed" : "pointer",
            display: "flex",
            alignItems: "center",
            gap: "6px",
            fontSize: "13px",
          }}
          onMouseEnter={(e) => {
            if (!isSaved) e.target.style.backgroundColor = "#15803d";
          }}
          onMouseLeave={(e) => {
            if (!isSaved) e.target.style.backgroundColor = "#16a34a";
          }}
        >
          <i
            className={isSaved ? "fas fa-check" : "fas fa-bookmark"}
            style={{ fontSize: "13px" }}
          ></i>
          {isSaved ? "Saved" : "Save Tariff"}
        </button>
      </div>
    </Modal>
  );
};

export default ProcedureDetailModal;
