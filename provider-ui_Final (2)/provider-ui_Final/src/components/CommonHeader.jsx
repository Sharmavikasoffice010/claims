// src/components/CommonHeader/CommonHeader.jsx
import React from "react";
import { useNavigate } from "react-router-dom";

const CommonHeader = () => {
  const navigate = useNavigate();
  const isLoggedIn = localStorage.getItem("isLoggedIn") === "true";

  const handleLogout = () => {
    localStorage.removeItem("isLoggedIn");
    navigate("/login", { replace: true });
  };

  return (
    <header
      style={{
        background: "linear-gradient(135deg, #2c3e50, #3498db)",
        color: "white",
        padding: "15px 0",
        fontSize: "22px",
        fontWeight: "700",
        boxShadow: "0 4px 15px rgba(0,0,0,0.2)",
        zIndex: 1000,
        position: "relative",
      }}
    >
      <div
        style={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          padding: "0 20px",
          maxWidth: "100%",
        }}
      >
        <span style={{ fontSize: "24px" }}>Claims Engine</span>

        {isLoggedIn && (
          <button
            onClick={handleLogout}
            style={{
              background: "#f44336",
              color: "white",
              border: "none",
              padding: "10px 20px",
              borderRadius: "8px",
              fontSize: "15px",
              fontWeight: "600",
              cursor: "pointer",
              boxShadow: "0 3px 10px rgba(244,67,54,0.4)",
              transition: "all 0.3s ease",
            }}
            onMouseOver={(e) => (e.target.style.background = "#d32f2f")}
            onMouseOut={(e) => (e.target.style.background = "#f44336")}
          >
            Logout
          </button>
        )}
      </div>
    </header>
  );
};

export default CommonHeader;
