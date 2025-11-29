import React, { useState, useRef, useEffect } from "react";

const CategoryFilter = ({ categories, selected, onSelect }) => {
  const [open, setOpen] = useState(false);
  const [search, setSearch] = useState("");
  const ref = useRef();

  useEffect(() => {
    const handleClick = (e) =>
      !ref.current?.contains(e.target) && setOpen(false);
    document.addEventListener("click", handleClick);
    return () => document.removeEventListener("click", handleClick);
  }, []);

  const filtered = categories.filter(
    (c) =>
      c.categoryName.toLowerCase().includes(search) ||
      c.categoryCode.toLowerCase().includes(search)
  );

  const selectedName =
    selected === "all"
      ? "All Categories"
      : categories.find((c) => c.categoryCode === selected)?.categoryName ||
        "All Categories";

  return (
  <div
  ref={ref}
  className="x-auto mt-8 mb-6 relative"
  style={{ marginTop: "26px", maxWidth: "2px" }}
>

    
      {/* Dropdown Button */}
      <button
        onClick={() => setOpen(!open)}
        className="px-6 py-3.5 bg-white border border-gray-300 rounded-2xl flex items-center justify-between gap-3 font-medium text-gray-700 shadow-sm hover:shadow-md hover:border-blue-400 transition-all w-80"
        style={{ padding: "10px" }}
      >
        <span>{selectedName}</span>
        <i
          className={`fas fa-chevron-down text-gray-500 text-sm transition-transform duration-200 ${
            open ? "rotate-180" : ""
          }`}
        ></i>
      </button>

      {/* Dropdown Menu */}
      {open && (
        <div className="absolute top-full mt-3 w-80 bg-white rounded-2xl shadow-2xl border border-gray-100 max-h-96 overflow-hidden z-50 animate-fadeIn">
          {/* Search Input */}
          <input
            type="text"
            value={search}
            onChange={(e) => setSearch(e.target.value.toLowerCase())}
            placeholder="🔍 Search category..."
            className="w-full p-3.5 border-b text-sm bg-gray-50 focus:bg-white focus:border-blue-400 focus:ring-1 focus:ring-blue-200 rounded-t-2xl outline-none transition-all"
          />

          {/* Category List */}
          <div className="overflow-y-auto max-h-80">
            <div
              onClick={() => {
                onSelect("all");
                setOpen(false);
              }}
              className="p-3.5 hover:bg-blue-50 cursor-pointer transition-colors flex justify-between items-center font-bold"
            >
              <span className="font-medium text-gray-700">All Categories</span>
              <span className="text-xs text-gray-500">
                ({categories.length})
              </span>
            </div>

            {filtered.map((c) => (
              <div
                key={c.id}
                onClick={() => {
                  onSelect(c.categoryCode);
                  setOpen(false);
                }}
                className="p-3.5 hover:bg-blue-50 cursor-pointer transition-colors flex justify-between items-center font-bold"
              >
                <span className="text-gray-700">{c.categoryName}</span>
                <span className="text-xs text-gray-500">
                  ({c.tariffMasters.length})
                </span>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
};

export default CategoryFilter;
