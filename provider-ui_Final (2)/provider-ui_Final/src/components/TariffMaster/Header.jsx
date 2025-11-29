import React from "react";

const Header = ({ savedCount, onSavedClick, onAddCategory }) => {
  return (
    <header className="bg-white/80 backdrop-blur-md shadow-sm border-b border-gray-100 sticky top-0 z-40">
      <div className="max-w-8xl mx-auto px-8 py-5 flex justify-between items-center">
        {/* Left Logo + Title */}
        <div className="flex items-center gap-4">
          <div className="w-12 h-12 bg-gradient-to-r from-blue-600 to-green-500 rounded-xl flex items-center justify-center text-white font-bold text-lg">
            MT
          </div>
          <h1 className="text-3xl font-extrabold bg-gradient-to-r from-blue-600 to-green-500 bg-clip-text text-transparent tracking-wide">
            MediTariff 
          </h1>
        </div>

        {/* Right Buttons */}
        <div className="flex items-center gap-5">
          {/* Saved Button */}
          <button
            onClick={onSavedClick}
            className="flex items-center gap-3 bg-blue-50 text-blue-700 px-6 py-3 rounded-xl font-medium text-base hover:bg-blue-100 transition-all duration-200 shadow-sm hover:shadow-md"
          >
            <span>Saved Tariffs</span>
            <span className="bg-blue-600 text-white text-xs px-3 py-1 rounded-full min-w-[28px] text-center">
              {savedCount}
            </span>
          </button>

          {/* Add Category Button */}
          <button
            onClick={onAddCategory}
            className="flex items-center justify-center gap-2 bg-gradient-to-r from-blue-600 to-green-500 text-white px-7 py-3 rounded-xl font-semibold text-base hover:shadow-lg transition-all duration-200"
          >
            <span className="whitespace-nowrap">Add Category + Procedure</span>
          </button>
        </div>
      </div>
    </header>
  );
};

export default Header;
