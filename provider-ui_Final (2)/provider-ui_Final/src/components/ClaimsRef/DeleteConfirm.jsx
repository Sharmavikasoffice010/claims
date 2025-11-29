
import React, { useState } from "react";

export default function DeleteConfirm({ open, name, onCancel, onConfirm }) {
  const [loading, setLoading] = useState(false);

  if (!open) return null;

  const handleDelete = async () => {
    try {
      setLoading(true);
      await onConfirm();
      setLoading(false);
    } catch {
      setLoading(false);
    }
  };

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center 
                 bg-black/50 backdrop-blur-sm px-4"
    >
      <div
        className="bg-white rounded-2xl w-full max-w-lg 
                   shadow-xl animate-fadeIn relative border border-gray-200"
        style={{
          padding: "28px",
          marginTop: "20px",
          marginBottom: "20px",
        }}
      >
        {/* Close button */}
        <button
          onClick={!loading ? onCancel : null}
          disabled={loading}
          className="absolute top-4 right-4 text-gray-500 hover:text-black transition"
          style={{ fontSize: "18px" }}
        >
          ✕
        </button>

        {/* Title */}
        <div className="flex items-center gap-2 mb-4">
          <span className="text-red-600 text-3xl">⚠</span>
          <h2 className="text-xl font-semibold text-gray-800">
            Delete Category
          </h2>
        </div>

        {/* Warning Box */}
        <div
          className="bg-red-50 text-red-700 border border-red-200 rounded-lg p-3 text-sm"
          style={{ marginBottom: "18px" }}
        >
          This action is permanent & cannot be undone.
        </div>

        {/* Description */}
        <p className="text-gray-700 text-sm leading-relaxed mb-6">
          Are you sure you want to delete{" "}
          <span className="font-semibold text-red-600">{name}</span>?
        </p>

        {/* Buttons */}
        <div className="flex justify-end gap-4">
          <button
            onClick={!loading ? onCancel : null}
            disabled={loading}
            className={`px-5 py-2 rounded-lg bg-gray-200 text-gray-700 font-medium 
                        hover:bg-gray-300 transition shadow-sm ${
                          loading ? "opacity-50 cursor-not-allowed" : ""
                        }`}
          >
            Cancel
          </button>

          <button
            onClick={handleDelete}
            disabled={loading}
            className={`px-5 py-2 rounded-lg text-white font-medium 
                        bg-red-600 hover:bg-red-700 shadow-md hover:shadow-lg 
                        flex items-center gap-2 transition ${
                          loading ? "opacity-70 cursor-wait" : ""
                        }`}
          >
            {loading ? (
              <>
                <span className="inline-block w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin"></span>
                Deleting...
              </>
            ) : (
              "Yes, Delete"
            )}
          </button>
        </div>
      </div>
    </div>
  );
}
