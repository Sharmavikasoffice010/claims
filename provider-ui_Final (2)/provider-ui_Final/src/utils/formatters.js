// src/utils/formatters.js
export const formatDate = (date) =>
  date
    ? new Date(date).toLocaleDateString("en-GB", {
        day: "numeric",
        month: "short",
        year: "numeric",
      })
    : "N/A";

export const highlightText = (text, term) =>
  term
    ? text.replace(
        new RegExp(term, "gi"),
        (m) => `<span class="bg-yellow-200">${m}</span>`
      )
    : text;
