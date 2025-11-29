// src/components/TariffMaster/SavedTariffsPage.jsx
import React from "react";
import { highlightText } from "../../utils/formatters";

const SavedTariffsPage = ({ saved, onBack, onView, onRemove }) => {
  return (
    <div className="max-w-7xl mx-auto px-6 py-10 font-[Inter,sans-serif]">
      {/* Header */}
      <div className="flex items-center gap-4 mb-8">
        <button
  onClick={onBack}
  className="text-blue-600 font-medium transition duration-200 ease-in-out hover:text-blue-800 hover:underline"
  style={{
    background: "none",
    border: "none",
    cursor: "pointer",
    fontSize: "15px",
    padding: "4px 8px",
    borderRadius: "6px",
    transition: "all 0.25s ease",
  }}
  onMouseEnter={(e) => {
    e.currentTarget.style.backgroundColor = "rgba(59,130,246,0.1)"; // light blue tint
    e.currentTarget.style.transform = "translateY(-1px)";
  }}
  onMouseLeave={(e) => {
    e.currentTarget.style.backgroundColor = "transparent";
    e.currentTarget.style.transform = "translateY(0)";
  }}
>
  ← Back
</button>

        <h2
          className="text-2xl font-bold text-gray-900"
          style={{ fontSize: "26px", fontWeight: "700" }}
        >
          Saved Procedures{" "}
          <span className="text-gray-500 font-medium">({saved.length})</span>
        </h2>
      </div>

      {/* Empty State */}
      {saved.length === 0 && (
        <div
          className="bg-gray-50 border border-gray-200 text-center text-gray-500 font-medium shadow-inner rounded-2xl"
          style={{
            padding: "50px",
            fontSize: "15px",
            boxShadow: "inset 0 1px 3px rgba(0,0,0,0.05)",
          }}
        >
          You haven’t saved any procedures yet.
        </div>
      )}

      {/* Cards Grid */}
      <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-7">
        {saved.map((p) => {
          const rate =
            p.tariffRateDTO?.providerTariffOverrideDTO?.overriddenRate ??
            p.tariffRateDTO.rate;

          return (
            <div
              key={p.id}
              onClick={() => onView(p)}
              className="bg-white rounded-2xl border border-gray-200 shadow-sm hover:shadow-md transition cursor-pointer"
              style={{
                padding: "22px 26px",
                boxShadow: "0 1px 3px rgba(0,0,0,0.06)",
                transition: "all 0.3s ease",
              }}
              onMouseEnter={(e) => {
                e.currentTarget.style.boxShadow = "0 6px 20px rgba(0,0,0,0.08)";
                e.currentTarget.style.transform = "translateY(-4px)";
              }}
              onMouseLeave={(e) => {
                e.currentTarget.style.boxShadow = "0 1px 3px rgba(0,0,0,0.06)";
                e.currentTarget.style.transform = "translateY(0)";
              }}
            >
              {/* Title & Remove */}
              <div className="flex justify-between items-start mb-2">
                <h4
                  className="font-semibold text-gray-800 leading-snug"
                  style={{
                    fontSize: "16px",
                    fontWeight: "600",
                    margin: 0,
                    marginRight: "10px",
                    flex: 1,
                  }}
                  dangerouslySetInnerHTML={{
                    __html: highlightText(p.procedureDesc, ""),
                  }}
                />

                <button
                  onClick={(e) => {
                    e.stopPropagation();
                    onRemove(p.id);
                  }}
                  className="text-red-500 hover:text-red-700 transition"
                  style={{
                    background: "none",
                    border: "none",
                    cursor: "pointer",
                    fontSize: "16px",
                  }}
                  title="Delete"
                >
                  <i className="fas fa-trash-alt"></i>
                </button>
              </div>

              {/* Procedure Code */}
              <p
                className="text-xs text-gray-500 mb-2"
                style={{ fontSize: "13px" }}
              >
                {p.procedureCode}
              </p>

              {/* Rate */}
              <div className="flex justify-between items-center">
                <p
                  className="text-green-600 font-bold"
                  style={{ fontSize: "22px" }}
                >
                  ${rate}
                </p>

                {p.tariffRateDTO?.providerTariffOverrideDTO && (
                  <span
                    className="text-amber-700 bg-amber-100 font-medium rounded-full"
                    style={{
                      fontSize: "12px",
                      padding: "3px 10px",
                      fontWeight: "600",
                    }}
                  >
                    Overridden
                  </span>
                )}
              </div>

              <hr
                className="my-4 border-gray-200"
                style={{ borderTopWidth: "1px" }}
              />

              {/* Bottom Info */}
              <div className="flex justify-between items-center">
                <p
                  className="text-gray-600 font-medium"
                  style={{ fontSize: "13px" }}
                >
                  {p.tariffRateDTO?.currency || "USD"}
                </p>
                <p className="text-gray-400" style={{ fontSize: "12px" }}>
                  Click to view →
                </p>
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
};

export default SavedTariffsPage;
