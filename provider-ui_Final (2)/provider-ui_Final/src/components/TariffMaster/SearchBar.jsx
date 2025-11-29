import React from "react";

const SearchBar = ({ value, onChange }) => {
  return (
    <div
      className="relative max-w-7x4 mx-auto mt-8 mb-6 px-2 transition-all duration-300"
      style={{ marginTop: "26px",padding: "10px"}}
    >
      {/* Search Icon */}
      {/* <i
        className="
          fas fa-search
          absolute left-5 top-1/2 -translate-y-1/2
          text-gray-400
          transition-all duration-300
          text-lg
          pointer-events-none
        "
      ></i> */}

      {/* Input Field */}
      <input
        type="text"
        value={value}
        onChange={(e) => onChange(e.target.value.toLowerCase())}
        placeholder="Search procedure, code, or category..."
       class="w-full pl-12 pr-6 py-4 text-lg border-2 border-gray-200 focus:outline-none focus:border-blue-500 focus:ring-4 focus:ring-blue-100 transition-all shadow-sm"
      />
    </div>
  );
};

export default SearchBar;
