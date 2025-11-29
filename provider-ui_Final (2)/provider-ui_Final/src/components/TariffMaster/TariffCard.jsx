import React from "react";
import { highlightText } from "../../utils/formatters";
import { deleteTariff, deleteTariffMaster } from "../../api/tariffApi";

const getRate = (t) => {
  if (!t.tariffRateDTO) return { rate: "N/A", old: null };
  const base = t.tariffRateDTO.rate || 0;
  const override = t.tariffRateDTO.providerTariffOverrideDTO;
  return override?.overriddenRate != null
    ? { rate: override.overriddenRate, old: base }
    : { rate: base, old: null };
};

const TariffCard = ({
  cat,
  searchTerm,
  saved,
  onAddProcedure,
  onEditProcedure,
  onViewProcedure,
  refresh,
}) => {
  const handleDeleteCat = async () => {
    if (!confirm("Delete entire category?")) return;
    try {
      await deleteTariff(cat.id);
      refresh();
    } catch {
      alert("Delete failed");
    }
  };

  const handleDeleteProc = async (id) => {
    if (!confirm("Delete procedure?")) return;
    try {
      await deleteTariffMaster(id);
      refresh();
    } catch {
      alert("Delete failed");
    }
  };

  return (
    <div
      className="w-full bg-white rounded-2xl shadow-sm border border-gray-200 overflow-visible my-8"
      style={{ marginTop: "26px" }}
    >
      {/* HEADER */}
      <div
        className="px-6 py-5 border-b border-gray-100 flex justify-between items-center bg-gray-50/60 rounded-t-2xl"
        style={{
          fontWeight: "bold",
          paddingTop: "10px",
          marginLeft: "10px",
        }}
      >
        {" "}
        <div>
          <h3
            className="text-[22px] font-bold text-gray-900"
            dangerouslySetInnerHTML={{
              __html: highlightText(cat.categoryName, searchTerm),
            }}
          />

          <p className="text-sm text-gray-500">{cat.categoryCode}</p>
        </div>
        <div className="flex gap-3">
          <button
            onClick={onAddProcedure}
            className="flex items-center gap-1.5 px-4 py-2 bg-blue-50 text-blue-700 rounded-lg text-sm font-medium hover:bg-blue-100 transition"
          >
            <i className="fas fa-plus"></i> Add
          </button>
          {/* <button
            onClick={() => onEditProcedure(cat)}
            className="flex items-center gap-1.5 px-4 py-2 bg-amber-50 text-amber-700 rounded-lg text-sm font-medium hover:bg-amber-100 transition"
          >
            <i className="fas fa-edit"></i> Edit
          </button> */}
          <button
            onClick={handleDeleteCat}
            className="flex items-center gap-1.5 px-4 py-2 bg-red-50 text-red-700 rounded-lg text-sm font-medium hover:bg-red-100 transition"
          >
            <i className="fas fa-trash"></i> Delete
          </button>
        </div>
      </div>

      {/* PROCEDURE LIST */}
      <div className="px-6 py-6">
        {cat.tariffMasters.length === 0 ? (
          <p className="text-center text-sm text-gray-400 italic py-4">
            No procedures found.
          </p>
        ) : (
          <div className="flex flex-col gap-5">
            {cat.tariffMasters.map((p) => {
              const r = getRate(p);
              const isSaved = saved.some((s) => s.id === p.id);
              return (
                <div
                  key={p.id}
                  onClick={() => onViewProcedure(p)}
                  className="rounded-xl border border-gray-100 hover:border-blue-200 hover:bg-blue-50/30 cursor-pointer transition-all duration-200 group shadow-sm"
                  style={{
                    marginTop: "10px",
                    padding: "10px",
                  }}
                >
                  <div className="flex justify-between items-start">
                    {/* LEFT SIDE */}
                    <div className="flex-1 pr-4">
                      <div className="flex items-center gap-2 flex-wrap">
                        <p
                          className="font-medium text-gray-900 group-hover:text-blue-600"
                          dangerouslySetInnerHTML={{
                            __html: highlightText(p.procedureDesc, searchTerm),
                          }}
                        />
                        {isSaved && (
                          <i className="fas fa-heart text-red-500 text-xs"></i>
                        )}
                      </div>
                      <p className="text-xs text-gray-500 mt-1">
                        {p.procedureCode} •{" "}
                        <span className="text-blue-600">
                          {cat.categoryName}
                        </span>
                      </p>
                    </div>

                    {/* RIGHT SIDE */}
                    <div className="text-right">
                      <p className="text-lg font-semibold text-green-600">
                        {typeof r.rate === "number"
                          ? `$${r.rate.toFixed(2)}`
                          : r.rate}
                      </p>
                      {r.old && (
                        <p className="text-sm text-gray-500">
                          Base: ${r.old.toFixed(2)}
                        </p>
                      )}
                    </div>
                  </div>

                  {/* HOVER ACTIONS */}
                  <div className="opacity-0 group-hover:opacity-100 transition mt-3 flex gap-4 justify-end">
                    <button
                      onClick={(e) => {
                        e.stopPropagation();
                        onEditProcedure(p);
                      }}
                      className="text-sm text-blue-600 hover:text-blue-800"
                    >
                      Edit
                    </button>
                    <button
                      onClick={(e) => {
                        e.stopPropagation();
                        handleDeleteProc(p.id);
                      }}
                      className="text-sm text-red-600 hover:text-red-800"
                    >
                      Delete
                    </button>
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </div>
    </div>
  );
};

export default TariffCard;
