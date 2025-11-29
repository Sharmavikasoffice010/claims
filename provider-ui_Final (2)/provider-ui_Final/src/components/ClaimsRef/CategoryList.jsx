import React from "react";
import useClaimsRef from "../../hooks/useClaimsRef";
import CategoryForm from "./CategoryForm";
import DeleteConfirm from "./DeleteConfirm";
import ExcelImportModal from "./ExcelImportModal";

export default function CategoryList() {
  const hook = useClaimsRef();
  const {
    categories,
    loading,
    error,
    create,
    update,
    remove,
    searchQuery,
    setSearchQuery,
    filterState,
    setFilterState,
    rowsPerPage,
    setRowsPerPage,
    currentPage,
    setCurrentPage,
    sortState,
    setSortState,
    getPage,
    exportJson,
    exportExcel,
  } = hook;

  const [showForm, setShowForm] = React.useState(false);
  const [formInitial, setFormInitial] = React.useState({});
  const [showDelete, setShowDelete] = React.useState(false);
  const [deleteName, setDeleteName] = React.useState("");
  const [deleteCode, setDeleteCode] = React.useState(null);
  const [showExcel, setShowExcel] = React.useState(false);
  const [saving, setSaving] = React.useState(false);

  const { pageData, total, totalPages, start } = getPage();

  React.useEffect(() => {
    setCurrentPage(1);
  }, [rowsPerPage, filterState, searchQuery]);

  const openAdd = () => {
    setFormInitial({});
    setShowForm(true);
  };

  const openEdit = (item) => {
    setFormInitial(item);
    setShowForm(true);
  };

  const handleSave = async (payload) => {
    setSaving(true);
    const finalPayload = {
      ...payload,
      updatedOn: new Date().toISOString(),
    };
    try {
      if (formInitial?.categoryCode) {
        await update(formInitial.categoryCode, finalPayload);
      } else {
        await create(finalPayload);
      }
      setShowForm(false);
    } catch (err) {
      alert("Category Code already exists.");
    } finally {
      setSaving(false);
    }
  };

  const doDelete = (code, name) => {
    setDeleteCode(code);
    setDeleteName(`${code} - ${name}`);
    setShowDelete(true);
  };

  const confirmDelete = async () => {
    try {
      await remove(deleteCode);
      setShowDelete(false);
    } catch {
      alert("Delete failed");
    }
  };

  const sortBy = (key) => {
    if (sortState.key === key) setSortState({ key, dir: -sortState.dir });
    else setSortState({ key, dir: 1 });
  };

  const onImport = async (rows) => {
    let added = 0,
      updated = 0;
    for (const r of rows) {
      const code = String(r.CategoryCode || "").trim();
      if (!code) continue;
      const payload = {
        categoryCode: code,
        categoryName: r.CategoryName || "",
        description: r.Description || "",
        createdOn: r.CreatedOn || new Date().toISOString(),
        updatedOn: r.UpdatedOn || new Date().toISOString(),
        isActive: String(r.IsActive).toLowerCase() !== "false",
      };
      try {
        await create(payload);
        added++;
      } catch {
        try {
          await update(code, payload);
          updated++;
        } catch (e2) {
          console.error("Import failed", e2);
        }
      }
    }
    alert(`Import finished! Added: ${added}, Updated: ${updated}`);
  };

  return (
    <div className="p-4 space-y-6" style={{ padding: "24px" }}>
      {/* FULL SCREEN LOADER (Initial API Loading + Saving)
      {(loading || saving) && (
        <div className="fixed inset-0 bg-black/40 z-[999] flex items-center justify-center backdrop-blur-sm">
          <div className="w-14 h-14 border-4 border-white border-t-transparent rounded-full animate-spin"></div>
        </div>
      )} */}

      {/* HEADER */}
      <div>
        <h1
          className="text-3xl font-bold text-gray-800"
          style={{ marginBottom: "6px" }}
        >
          Category Management
        </h1>
        <hr className="border-gray-500 mt-2" />
        <p className="text-gray-500 mt-1 text-sm"></p>
      </div>

      {/* SUMMARY CARDS + LOADER */}
      <div
        className="grid grid-cols-1 md:grid-cols-3 gap-4 relative"
        style={{ marginTop: "12px" }}
      >
        {loading ? (
          // Skeleton Loader for Summary Cards
          <>
            {[1, 2, 3].map((i) => (
              <div
                key={i}
                className="bg-gray-200 border-l-4 border-gray-400 p-4 rounded-xl animate-pulse"
                style={{
                  padding: "18px",
                  borderRadius: "14px",
                  height: "100px",
                }}
              >
                <div className="h-6 bg-gray-300 rounded w-3/4 mb-2"></div>
                <div className="h-8 bg-gray-400 rounded w-1/2"></div>
              </div>
            ))}
          </>
        ) : (
          <>
            <div
              className="bg-blue-50 border-l-4 border-blue-600 p-4 rounded-xl"
              style={{ padding: "18px", borderRadius: "14px" }}
            >
              <h4 className="text-lg font-bold text-blue-700">
                Total Categories
              </h4>
              <p className="text-2xl font-semibold text-blue-900">
                {categories.length}
              </p>
            </div>
            <div
              className="bg-green-50 border-l-4 border-green-600 p-4 rounded-xl"
              style={{ padding: "18px", borderRadius: "14px" }}
            >
              <h4 className="text-lg font-bold text-green-700">Active</h4>
              <p className="text-2xl font-semibold text-green-900">
                {categories.filter((x) => x.isActive).length}
              </p>
            </div>
            <div
              className="bg-red-50 border-l-4 border-red-600 p-4 rounded-xl"
              style={{ padding: "18px", borderRadius: "14px" }}
            >
              <h4 className="text-lg font-bold text-red-700">Inactive</h4>
              <p className="text-2xl font-semibold text-red-900">
                {categories.filter((x) => !x.isActive).length}
              </p>
            </div>
          </>
        )}
      </div>

      {/* SEARCH & FILTER BAR */}
      <div
        className="bg-white shadow rounded-xl flex flex-wrap gap-4 items-center"
        style={{
          padding: "16px",
          borderRadius: "16px",
          marginTop: "14px",
        }}
      >
        {/* SEARCH BAR */}
        <div
          className="flex items-center bg-gray-100 rounded-lg focus-within:ring-2 focus-within:ring-green-400 focus-within:border-green-400 transition-shadow duration-300 hover:shadow-md"
          style={{
            padding: "10px 14px",
            width: "45%",
            minWidth: "300px",
          }}
        >
          <i className="fa fa-search text-gray-500"></i>
          <input
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            placeholder="Search code, name or description..."
            className="ml-2 bg-transparent outline-none w-full text-sm"
          />
        </div>

        {/* ROWS PER PAGE */}
        <div className="flex items-center gap-2">
          <span className="text-sm text-gray-600">Rows</span>
          <select
            value={rowsPerPage}
            onChange={(e) => setRowsPerPage(parseInt(e.target.value))}
            className="border rounded-lg transition duration-200 hover:ring-2 hover:ring-green-400 focus:outline-none"
            style={{ padding: "6px 10px", fontSize: "14px" }}
          >
            <option value={4}>4</option>
            <option value={8}>8</option>
            <option value={12}>12</option>
          </select>
        </div>

        {/* FILTER BUTTONS */}
        <div className="flex gap-2 items-center">
          <button
            onClick={() => setFilterState("all")}
            className={`rounded-full text-sm font-medium transition-transform duration-200 transform hover:scale-105 ${
              filterState === "all" ? "bg-blue-600 text-white" : "bg-gray-200"
            }`}
            style={{ padding: "8px 18px" }}
          >
            All
          </button>
          <button
            onClick={() => setFilterState("active")}
            className={`rounded-full text-sm font-medium transition-transform duration-200 transform hover:scale-105 ${
              filterState === "active"
                ? "bg-green-600 text-white"
                : "bg-gray-200"
            }`}
            style={{ padding: "8px 18px" }}
          >
            Active
          </button>
          <button
            onClick={() => setFilterState("inactive")}
            className={`rounded-full text-sm font-medium transition-transform duration-200 transform hover:scale-105 ${
              filterState === "inactive"
                ? "bg-red-600 text-white"
                : "bg-gray-200"
            }`}
            style={{ padding: "8px 18px" }}
          >
            Inactive
          </button>
        </div>

        {/* RIGHT SIDE BUTTONS */}
        <div className="ml-auto flex gap-3">
          {/* <button
            onClick={exportJson}
            className="bg-emerald-600 text-white rounded-lg shadow transition-transform duration-200 transform hover:scale-105 hover:shadow-lg"
            style={{ padding: "10px 18px" }}
          >
            Export JSON
          </button>
          <button
            onClick={() => exportExcel(window.XLSX)}
            className="bg-sky-600 text-white rounded-lg shadow transition-transform duration-200 transform hover:scale-105 hover:shadow-lg"
            style={{ padding: "10px 18px" }}
          >
            Export Excel
          </button>
          <button
            onClick={() => setShowExcel(true)}
            className="bg-indigo-600 text-white rounded-lg shadow transition-transform duration-200 transform hover:scale-105 hover:shadow-lg"
            style={{ padding: "10px 18px" }}
          >
            Import Excel
          </button> */}
          <button
            onClick={openAdd}
            className="bg-blue-700 text-white rounded-lg shadow transition-transform duration-200 transform hover:scale-105 hover:shadow-lg"
            style={{ padding: "10px 18px" }}
          >
            + Add Category
          </button>
        </div>
      </div>

      {/* TABLE + PAGINATION WITH LOADER */}
      <div
        className="bg-white shadow-xl rounded-2xl overflow-hidden relative overflow-x-auto"
        style={{
          marginTop: "20px",
          borderRadius: "18px",
          minHeight: "400px",
        }}
      >
        {loading ? (
          // Table Skeleton Loader
          <div className="p-8 space-y-4">
            {[...Array(6)].map((_, i) => (
              <div key={i} className="grid grid-cols-7 gap-4 animate-pulse">
                <div className="h-10 bg-gray-200 rounded"></div>
                <div className="h-10 bg-gray-200 rounded"></div>
                <div className="h-10 bg-gray-200 rounded col-span-2"></div>
                <div className="h-10 bg-gray-200 rounded"></div>
                <div className="h-10 bg-gray-200 rounded"></div>
                <div className="h-10 bg-gray-200 rounded flex gap-2 justify-center">
                  <div className="h-8 w-16 bg-gray-300 rounded"></div>
                  <div className="h-8 w-16 bg-gray-300 rounded"></div>
                </div>
              </div>
            ))}
          </div>
        ) : (
          <>
            <table className="min-w-full border-collapse">
              <thead
                className="text-white sticky top-0"
                style={{
                  fontSize: "15px",
                  background: "linear-gradient(135deg, #2c3e50, #3498db)",
                }}
              >
                <tr>
                  {[
                    { key: "categoryCode", label: "Code" },
                    { key: "categoryName", label: "Name" },
                    { key: "description", label: "Description" },
                    { key: "createdOn", label: "Created On" },
                    { key: "updatedOn", label: "Updated On" },
                  ].map((h) => (
                    <th
                      key={h.key}
                      className="p-3 text-left cursor-pointer"
                      onClick={() => sortBy(h.key)}
                      style={{ padding: "12px 16px" }}
                    >
                      {h.label}
                    </th>
                  ))}
                  <th
                    className="p-3 text-center"
                    style={{ padding: "12px 16px" }}
                  >
                    Active
                  </th>
                  <th
                    className="p-3 text-center"
                    style={{ padding: "12px 16px" }}
                  >
                    Actions
                  </th>
                </tr>
              </thead>
              <tbody>
                {pageData.map((c) => (
                  <tr
                    key={c.categoryCode}
                    className="border-b hover:bg-gray-50 transition"
                    style={{
                      borderBottom: "1px solid #eee",
                      cursor: "pointer",
                    }}
                  >
                    <td
                      className="p-3 font-semibold"
                      style={{ padding: "12px 16px" }}
                    >
                      {c.categoryCode}
                    </td>
                    <td className="p-3" style={{ padding: "12px 16px" }}>
                      {c.categoryName}
                    </td>
                    <td className="p-3" style={{ padding: "12px 16px" }}>
                      {c.description}
                    </td>
                    <td className="p-3" style={{ padding: "12px 16px" }}>
                      {c.createdOn
                        ? new Date(c.createdOn).toLocaleString()
                        : "-"}
                    </td>
                    <td className="p-3" style={{ padding: "12px 16px" }}>
                      {c.updatedOn
                        ? new Date(c.updatedOn).toLocaleString()
                        : "-"}
                    </td>
                    <td
                      className="p-3 text-center"
                      style={{ padding: "12px 16px" }}
                    >
                      {c.isActive ? (
                        <span className="text-green-600 font-bold">Active</span>
                      ) : (
                        <span className="text-red-600 font-bold">InActive</span>
                      )}
                    </td>
                    <td
                      className="p-3 text-center flex justify-center gap-2"
                      style={{ padding: "12px 16px" }}
                    >
                      <button
                        onClick={() => openEdit(c)}
                        className="bg-yellow-500 text-white rounded-lg shadow"
                        style={{
                          padding: "6px 14px",
                          borderRadius: "10px",
                          fontSize: "13px",
                          fontWeight: "600",
                        }}
                      >
                        Edit
                      </button>
                      <button
                        onClick={() => doDelete(c.categoryCode, c.categoryName)}
                        className="bg-red-600 text-white rounded-lg shadow"
                        style={{
                          padding: "6px 14px",
                          borderRadius: "10px",
                          fontSize: "13px",
                          fontWeight: "600",
                        }}
                      >
                        Delete
                      </button>
                    </td>
                  </tr>
                ))}

                {pageData.length === 0 && !loading && (
                    <tr>
                      <td colSpan={8} className="py-12 text-gray-500">
                        <div className="flex flex-col items-center justify-center">
                          <img
                            src="https://cdn-icons-png.flaticon.com/512/4076/4076549.png"
                            alt="No rules"
                            className="w-20 mb-4 opacity-70"
                          />
                          <p className="text-center text-red-500 font-semibold">
                            No Category  found.Failed to load Data
                          </p>
                        </div>
                      </td>
                    </tr>
                  )}
              </tbody>
            </table>

            {/* PAGINATION */}
            <div
              className="p-4 flex items-center justify-between text-sm"
              style={{ padding: "18px" }}
            >
              <span>
                Showing {Math.min(start + 1, total)} -{" "}
                {Math.min(start + rowsPerPage, total)} of {total}
              </span>
              <div className="flex gap-2">
                {Array.from({ length: totalPages }).map((_, i) => (
                  <button
                    key={i}
                    onClick={() => setCurrentPage(i + 1)}
                    className={`px-3 py-1 rounded-lg shadow text-sm ${
                      currentPage === i + 1
                        ? "bg-blue-600 text-white"
                        : "bg-gray-200 text-gray-700 hover:bg-gray-300"
                    }`}
                    style={{
                      padding: "8px 14px",
                      borderRadius: "10px",
                    }}
                  >
                    {i + 1}
                  </button>
                ))}
              </div>
            </div>
          </>
        )}
      </div>

      {/* FORM MODAL */}
      {showForm && (
        <div className="fixed inset-0 bg-black/40 backdrop-blur-sm z-50 flex items-center justify-center p-4">
          <div
            className="bg-white rounded-2xl shadow-2xl w-full md:w-2/3 lg:w-1/2 p-6 relative"
            style={{
              borderRadius: "18px",
              padding: "26px",
              width: "90%",
              maxWidth: "750px",
              margin: "0 auto",
            }}
          >
            <button
              onClick={() => setShowForm(false)}
              className="absolute top-3 right-3 text-gray-500 transition duration-200"
              style={{
                fontSize: "20px",
                cursor: "pointer",
              }}
              onMouseEnter={(e) => (e.target.style.color = "red")}
              onMouseLeave={(e) => (e.target.style.color = "gray")}
            >
              ✕
            </button>
            <h2
              className="text-xl font-semibold text-gray-700 mb-4"
              style={{ marginBottom: "18px" }}
            >
              {formInitial?.categoryCode ? "Edit Category" : "Add Category"}
            </h2>
            <CategoryForm
              initial={formInitial}
              onSave={handleSave}
              onCancel={() => setShowForm(false)}
              saving={saving}
            />
          </div>
        </div>
      )}

      {/* DELETE MODAL */}
      <DeleteConfirm
        open={showDelete}
        name={deleteName}
        onCancel={() => setShowDelete(false)}
        onConfirm={confirmDelete}
      />

      {/* EXCEL MODAL */}
      <ExcelImportModal
        open={showExcel}
        onClose={() => setShowExcel(false)}
        onImport={onImport}
      />
    </div>
  );
}
