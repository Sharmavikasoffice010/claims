import React from "react";

// Convert ANY date → HTML datetime-local format in LOCAL time (IST)
function toLocalInputFormat(date) {
  if (!date) return "";
  const d = new Date(date);
  d.setMinutes(d.getMinutes() - d.getTimezoneOffset());
  return d.toISOString().slice(0, 16);
}

export default function CategoryForm({
  initial = {},
  onSave,
  onCancel,
  saving = false,
}) {
  const isEdit = Boolean(initial.categoryCode);

  const [form, setForm] = React.useState({
    categoryCode: initial.categoryCode || "",
    categoryName: initial.categoryName || "",
    description: initial.description || "",
    isActive: initial.isActive !== undefined ? initial.isActive : true,
  });

  const [errors, setErrors] = React.useState({
    categoryCode: false,
    categoryName: false,
  });

  React.useEffect(() => {
    setForm({
      categoryCode: initial.categoryCode || "",
      categoryName: initial.categoryName || "",
      description: initial.description || "",
      isActive: initial.isActive !== undefined ? initial.isActive : true,
    });
  }, [initial]);

  const handle = (key) => (e) => {
    const value = e.target.value;
    setForm((prev) => ({ ...prev, [key]: value }));
    setErrors((e) => ({ ...e, [key]: false }));
  };

  const submit = (e) => {
    e.preventDefault();

    let hasError = false;
    let newErrors = { categoryCode: false, categoryName: false };

    if (!form.categoryCode.trim()) {
      newErrors.categoryCode = true;
      hasError = true;
    }

    if (!form.categoryName.trim()) {
      newErrors.categoryName = true;
      hasError = true;
    }

    setErrors(newErrors);

    if (hasError) return;

    const payload = {
      categoryCode: form.categoryCode.trim(),
      categoryName: form.categoryName.trim(),
      description: form.description,
      isActive: form.isActive,
    };

    onSave(payload);
  };

  return (
    <div
      style={{
        width: "90%",
        maxWidth: "750px", // <-- shrink width here
        margin: "0 auto",
      }}
    >
      <form
        onSubmit={submit}
        className="grid grid-cols-1 md:grid-cols-2 gap-6 p-2"
        style={{ animation: "fadeIn 0.3s ease" }}
      >
        {/* Header */}
        <div className="md:col-span-2">
          <h3 className="text-xl font-semibold text-gray-800">
            Category Details
          </h3>
          <hr className="border-gray-300 mt-2" />
        </div>

        {/* Category Code */}
        <div>
          <label className="text-sm font-semibold text-gray-700">
            Category Code <span style={{ color: "red" }}>*</span>
          </label>
          <input
            value={form.categoryCode}
            onChange={handle("categoryCode")}
            disabled={isEdit}
            className={`mt-1 w-full border rounded-lg bg-white focus:ring-2 focus:ring-green-500 transition shadow-sm hover:shadow ${
              errors.categoryCode ? "border-red-500" : "border-gray-300"
            }`}
            placeholder="e.g. MED-101"
            style={{ padding: "10px 14px" }}
          />
          {errors.categoryCode && (
            <p className="text-red-500 text-sm mt-1">Required: Category Code</p>
          )}
        </div>

        {/* Category Name */}
        <div>
          <label className="text-sm font-semibold text-gray-700">
            Category Name <span style={{ color: "red" }}>*</span>
          </label>
          <input
            value={form.categoryName}
            onChange={handle("categoryName")}
            className={`mt-1 w-full border rounded-lg bg-white focus:ring-2 focus:ring-green-500 transition shadow-sm hover:shadow ${
              errors.categoryName ? "border-red-500" : "border-gray-300"
            }`}
            placeholder="Cardiology"
            style={{ padding: "10px 14px" }}
          />
          {errors.categoryName && (
            <p className="text-red-500 text-sm mt-1">Required: Category Name</p>
          )}
        </div>

        {/* Description */}
        <div className="md:col-span-2">
          <label className="text-sm font-semibold text-gray-700">
            Description <span style={{ color: "red" }}>*</span>
          </label>
          <textarea
            value={form.description}
            onChange={handle("description")}
            className="mt-1 w-full border rounded-lg bg-white focus:ring-2 focus:ring-green-500 transition shadow-sm hover:shadow"
            placeholder="Write description..."
            style={{ padding: "12px 14px", height: "120px" }}
          />
          {errors.categoryName && (
            <p className="text-red-500 text-sm mt-1">Required: Description</p>
          )}
        </div>

        {/* STATUS (only in Edit Mode) */}
        {isEdit && (
          <div className="md:col-span-2 mt-2">
            <label
              className="text-sm font-semibold text-gray-700"
              style={{
                fontWeight: "bold",
                marginLeft: "7px",
              }}
            >
              Status
            </label>
            <div className="mt-2 flex items-center">
              <button
                type="button"
                onClick={() =>
                  setForm((prev) => ({ ...prev, isActive: !prev.isActive }))
                }
                className="relative rounded-full transition-colors duration-300 focus:outline-none"
                style={{
                  width: "60px",
                  height: "30px",
                  backgroundColor: form.isActive ? "#16a34a" : "#dc2626",
                }}
              >
                <span
                  style={{
                    position: "absolute",
                    top: "2px",
                    left: form.isActive ? "32px" : "2px",
                    width: "26px",
                    height: "26px",
                    borderRadius: "50%",
                    backgroundColor: "#fff",
                    transition: "left 0.3s",
                    boxShadow: "0 1px 3px rgba(0,0,0,0.3)",
                  }}
                />
              </button>
              <span
                className="ml-3 text-sm font-medium text-gray-700"
                style={{
                  marginLeft: "5px",
                  fontWeight: "bold",
                }}
              >
                {form.isActive ? "Active" : "Inactive"}
              </span>
            </div>
          </div>
        )}

        {/* BUTTONS */}
        <div className="md:col-span-2 flex justify-end gap-4 mt-5">
          {/* CANCEL */}
          <button
            type="button"
            onClick={onCancel}
            className="rounded-lg text-white bg-red-500 hover:bg-red-600 transition shadow-sm"
            style={{ padding: "10px" }}
          >
            Cancel
          </button>

          {/* SAVE / UPDATE */}
          <button
            type="submit"
            disabled={saving}
            className="rounded-lg text-white shadow-sm transition"
            style={{
              padding: "10px",
              backgroundColor: saving
                ? "#86efac" // green-300
                : "#16a34a", // green-600
            }}
          >
            {saving
              ? isEdit
                ? "Updating..."
                : "Saving..."
              : isEdit
              ? "Update"
              : "Save"}
          </button>
        </div>
      </form>
    </div>
  );
}
