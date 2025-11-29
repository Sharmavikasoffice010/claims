import React from "react";

export default function ExcelImportModal({ open, onClose, onImport }) {
  const [preview, setPreview] = React.useState([]);
  const [selectAll, setSelectAll] = React.useState(true);

  React.useEffect(() => {
    if (!open) {
      setPreview([]);
      setSelectAll(true);
    }
  }, [open]);

  const handleFile = (e) => {
    const file = e.target.files[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = (ev) => {
      const data = new Uint8Array(ev.target.result);
      const XLSX = window.XLSX;

      const workbook = XLSX.read(data, { type: "array" });
      const sheet = workbook.Sheets[workbook.SheetNames[0]];
      let json = XLSX.utils.sheet_to_json(sheet, { defval: "" });

      json = json.map((row) => ({
        CategoryCode:
          row.CategoryCode || row["Category Code"] || row.Code || "",
        CategoryName: row.CategoryName || row.Name || "",
        Description: row.Description || row.Desc || "",
        CreatedOn: row.CreatedOn || "",
        UpdatedOn: row.UpdatedOn || "",
        IsActive: row.IsActive || true,
      }));

      const normalized = json.map((row) => ({
        row,
        valid: !!String(row.CategoryCode).trim(),
        selected: !!String(row.CategoryCode).trim(),
      }));

      setPreview(normalized);
      setSelectAll(normalized.every((x) => x.selected));
    };

    reader.readAsArrayBuffer(file);
  };

  const toggleRow = (i) => {
    const cp = [...preview];
    cp[i].selected = !cp[i].selected;
    setPreview(cp);
    setSelectAll(cp.every((x) => x.selected));
  };

  const toggleAll = () => {
    const newValue = !selectAll;
    setSelectAll(newValue);
    setPreview((p) => p.map((r) => ({ ...r, selected: newValue })));
  };

  const importRows = () => {
    const rows = preview.filter((p) => p.selected && p.valid).map((p) => p.row);
    onImport(rows);
    onClose();
  };

  if (!open) return null;

  return (
    <div className="fixed inset-0 z-50 bg-black/40 backdrop-blur-sm flex items-center justify-center">
      <div
        className="bg-white rounded-2xl p-6 w-11/12 md:w-3/4 shadow-2xl animate-fadeIn"
        style={{ marginTop: "10px", marginBottom: "10px", padding: "17px" }}
      >
        {/* Header */}
        <div className="flex justify-between items-center pb-3 border-b">
          <h2 className="text-xl font-semibold text-gray-800">Excel Preview</h2>

          <button
            className="text-2xl text-gray-500 hover:text-gray-800 transition"
            onClick={onClose}
          >
            ✕
          </button>
        </div>

        {/* File Input */}
        <div
          className="flex flex-col sm:flex-row sm:items-center gap-3 mb-4 mt-4"
          style={{ marginTop: "10px", marginBottom: "10px" }}
        >
          <label className="flex items-center gap-2 px-4 py-2 bg-gray-100 rounded-lg border cursor-pointer hover:bg-gray-200 transition w-fit">
            {/* Animated icon */}
            <span
              className="text-blue-600 text-2xl animate-pulse"
              style={{ animationDuration: "1.8s" }}
            >
              ⬆️
            </span>

            <span className="font-medium text-gray-800">Choose File</span>

            <input
              type="file"
              accept=".xlsx,.xls"
              onChange={handleFile}
              className="hidden"
            />
          </label>

          {preview.length > 0 && (
            <span className="text-sm text-gray-600">
              {preview.length} rows loaded
            </span>
          )}
        </div>

        {/* Preview Table */}
        <div className="mt-4 max-h-80 overflow-auto border rounded-lg shadow-inner">
          <table className="w-full text-sm border-collapse">
            <thead className="bg-gray-100 sticky top-0">
              <tr>
                <th className="p-2 text-center">
                  <input
                    type="checkbox"
                    checked={selectAll}
                    onChange={toggleAll}
                  />
                </th>
                <th className="p-2">#</th>
                <th className="p-2">Code</th>
                <th className="p-2">Name</th>
                <th className="p-2">Description</th>
                <th className="p-2">Created</th>
                <th className="p-2">Updated</th>
                <th className="p-2">Active</th>
              </tr>
            </thead>

            <tbody>
              {preview.map((p, i) => (
                <tr
                  key={i}
                  className={`border-b ${
                    p.valid ? "hover:bg-gray-50" : "bg-red-50"
                  }`}
                >
                  <td className="p-2 text-center">
                    <input
                      type="checkbox"
                      checked={p.selected}
                      onChange={() => toggleRow(i)}
                    />
                  </td>
                  <td className="p-2">{i + 1}</td>
                  <td className="p-2">{p.row.CategoryCode}</td>
                  <td className="p-2">{p.row.CategoryName}</td>
                  <td className="p-2">{p.row.Description}</td>
                  <td className="p-2">{p.row.CreatedOn}</td>
                  <td className="p-2">{p.row.UpdatedOn}</td>
                  <td className="p-2">{p.row.IsActive ? "Yes" : "No"}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {/* Footer */}
        <div
          className="mt-6 flex justify-end gap-4"
          style={{ marginTop: "10px", marginBottom: "10px" }}
        >
          <button
            onClick={onClose}
            className="px-5 py-2 bg-gray-200 text-gray-700 rounded-lg hover:bg-gray-300 transition"
          >
            Close
          </button>

          <button
            onClick={importRows}
            className="px-5 py-2 bg-green-600 text-white rounded-lg shadow hover:bg-green-700 hover:shadow-lg transform transition hover:-translate-y-0.5"
          >
            Import Selected
          </button>
        </div>
      </div>
    </div>
  );
}
