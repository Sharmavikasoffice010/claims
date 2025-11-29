// src/components/Layout.jsx
import React from "react";
import { Link, useLocation } from "react-router-dom";

const Layout = ({ children }) => {
  const location = useLocation();

  const isActive = (path) => {
    if (path === "/providers") return location.pathname === "/providers";
    if (path === "/tariffs") return location.pathname.startsWith("/tariffs");
    return false;
  };

  const linkStyle = (path) => {
    const active = isActive(path);
    return {
      textDecoration: "none",
      color: active ? "white" : "#2c3e50",
      background: active
        ? "linear-gradient(135deg, #2c3e50, #3498db)"
        : "transparent",
      padding: "14px 20px",
      display: "flex",
      alignItems: "center",
      gap: "12px",
      borderRadius: "10px",
      fontWeight: "600",
      fontSize: "15px",
      marginBottom: "12px",
      transition: "all 0.3s ease",
      transform: active ? "translateX(8px)" : "translateX(0)",
      boxShadow: active ? "0 4px 15px rgba(52, 152, 219, 0.3)" : "none",
    };
  };

  const handleMouseEnter = (e) => {
    const isActive = e.target.style.background.includes("linear-gradient");
    if (!isActive) {
      e.target.style.background = "rgb(44, 62, 80)";
      e.target.style.color = "white";
      e.target.style.transform = "translateX(5px)";
    }
  };

  const handleMouseLeave = (e) => {
    const isActive = e.target.style.background.includes("linear-gradient");
    if (!isActive) {
      e.target.style.background = "transparent";
      e.target.style.color = "#2c3e50";
      e.target.style.transform = "translateX(0)";
    }
  };

  return (
    <div style={{ display: "flex", flex: 1, minHeight: "calc(100vh - 70px)" }}>
      <nav
        style={{
          width: "260px",
          backgroundColor: "#f8fafc",
          padding: "30px 20px",
          borderRight: "1px solid #e2e8f0",
          boxShadow: "2px 0 15px rgba(0,0,0,0.05)",
        }}
      >
        <ul style={{ listStyle: "none", padding: 0, margin: 0 }}>
          {/* DASHBOARD - TOP PE */}
          <li>
            <Link
              to="/"
              style={linkStyle("/")}
              onMouseEnter={handleMouseEnter}
              onMouseLeave={handleMouseLeave}
            >
              <span style={{ fontSize: "20px" }}>Dashboard</span>
            </Link>
          </li>

          <li>
            <Link
              to="/providers"
              style={linkStyle("/providers")}
              onMouseEnter={handleMouseEnter}
              onMouseLeave={handleMouseLeave}
            >
              <span style={{ fontSize: "18px" }}>Providers Info</span>
            </Link>
          </li>

          <li>
            <Link
              to="/tariffs"
              style={linkStyle("/tariffs")}
              onMouseEnter={handleMouseEnter}
              onMouseLeave={handleMouseLeave}
            >
              <span style={{ fontSize: "18px" }}>Tariff Master</span>
            </Link>
          </li>

           <li>
              <Link
                to="/Category"
                 style={linkStyle("/Category")}
              onMouseEnter={handleMouseEnter}
              onMouseLeave={handleMouseLeave}
              >
                 <span style={{ fontSize: "18px" }}>Category</span>
              </Link>
            </li>
        </ul>
      </nav>

      <main
        style={{
          flex: 1,
          padding: "35px",
          backgroundColor: "#ffffff",
          overflowY: "auto",
        }}
      >
        {children}
      </main>
    </div>
  );
};

export default Layout;
