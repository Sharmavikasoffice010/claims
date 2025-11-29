import React, { useState } from "react";
import { useNavigate } from "react-router-dom";

const LoginPage = () => {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const navigate = useNavigate();

  const handleLogin = (e) => {
    e.preventDefault();
    if (email === "admin@claimengine.com" && password === "admin123") {
      localStorage.setItem("isLoggedIn", "true");
      navigate("/"); // ←  / (Dashboard)
    } else {
      alert("Invalid! Use: admin@claimengine.com / admin123");
    }
  };

  return (
    <>
      <style>{`
        @import url('https://fonts.googleapis.com/css2?family=Poppins:wght@400;600&display=swap');

        * {
          margin: 0;
          padding: 0;
          box-sizing: border-box;
          font-family: 'Poppins', sans-serif;
        }

        body, #root {
          height: 100vh;
          width: 100vw;
          background: linear-gradient(135deg, #0288d1, #004d60);
          display: flex;
          justify-content: center;
          align-items: center;
          overflow: hidden;
        }

        /* 🟢 Floating Circles (visible + animated) */
        .circle {
          position: absolute;
          border-radius: 50%;
          opacity: 0.7;
          z-index: 0;
          filter: blur(10px);
          animation: move 9s ease-in-out infinite alternate;
        }

        .circle1 {
          width: 380px;
          height: 380px;
          background: radial-gradient(circle at 30% 30%, #00e5ff, #0097a7);
          top: -80px;
          left: -80px;
          animation-delay: 0s;
        }

        .circle2 {
          width: 260px;
          height: 260px;
          background: radial-gradient(circle at 60% 60%, #26c6da, #007b8a);
          bottom: 100px;
          right: 150px;
          animation-delay: 3s;
        }

        @keyframes move {
          0% { transform: translateY(0) scale(1); }
          100% { transform: translateY(-30px) scale(1.05); }
        }

        @keyframes fadeInUp {
          from { transform: translateY(40px); opacity: 0; }
          to { transform: translateY(0); opacity: 1; }
        }

        /* 💎 Login Card */
        .login-card {
          animation: fadeInUp 1s ease;
          width: 380px;
          padding: 2.5rem;
          background: rgba(255, 255, 255, 0.12);
          border-radius: 16px;
          backdrop-filter: blur(15px);
          border: 1px solid rgba(255, 255, 255, 0.2);
          box-shadow: 0 8px 40px rgba(0,0,0,0.25);
          position: relative;
          z-index: 2;
        }

        .logo {
          width: 64px;
          margin: 0 auto 10px auto;
          display: block;
          animation: floatLogo 3s ease-in-out infinite;
        }

        @keyframes floatLogo {
          0%, 100% { transform: translateY(0); }
          50% { transform: translateY(-6px); }
        }

        .title {
          font-size: 1.8rem;
          font-weight: 600;
          color: #fff;
        }

        .subtitle {
          color: #b2ebf2;
          font-size: 0.9rem;
          margin-bottom: 1.5rem;
        }

        /* ✨ Floating Label Inputs */
        .input-group {
          position: relative;
          margin-bottom: 1.5rem;
        }

        .input-field {
          width: 100%;
          padding: 12px 14px;
          border: none;
          outline: none;
          border-radius: 6px;
          background: rgba(255,255,255,0.2);
          color: #fff;
          font-size: 0.95rem;
          transition: all 0.3s ease;
        }

        /* 🧠 Autofill remove + uniform look */
        input:-webkit-autofill,
        input:-webkit-autofill:focus {
          transition: background-color 600000s 0s, color 600000s 0s;
        }

        .input-field::placeholder {
          color: transparent;
        }

        .input-label {
          position: absolute;
          left: 14px;
          top: 13px;
          color: #c8f8ff;
          font-size: 14px;
          pointer-events: none;
          transition: all 0.3s ease;
        }

        .input-field:focus + .input-label,
        .input-field:not(:placeholder-shown) + .input-label {
          top: -10px;
          left: 10px;
          font-size: 12px;
          color: #00e5ff;
          background: rgba(0, 0, 0, 0.3);
          padding: 0 5px;
          border-radius: 4px;
        }

        .login-btn {
          width: 100%;
          padding: 12px;
          background: linear-gradient(90deg, #00e5ff, #00bfa5);
          border: none;
          border-radius: 6px;
          font-weight: 600;
          color: #003b5c;
          font-size: 1rem;
          cursor: pointer;
          transition: 0.3s ease;
        }

        .login-btn:hover {
          transform: scale(1.03);
          box-shadow: 0 4px 15px rgba(0,229,255,0.3);
        }

        .footer-text {
          color: #b2ebf2;
          margin-top: 1rem;
          font-size: 0.9rem;
        }

        .footer-text a {
          color: #00e5ff;
          text-decoration: none;
          font-weight: 500;
        }

        .footer-text a:hover {
          text-decoration: underline;
        }
      `}</style>

      {/* 🟣 Animated Background Circles */}
      <div className="circle circle1"></div>
      <div className="circle circle2"></div>

      {/* 💠 Login Card */}
      <div className="login-card text-center">
        <img
          src="https://cdn-icons-png.flaticon.com/512/942/942799.png"
          alt="Logo"
          className="logo"
        />

        <h1 className="title">Claim Engine</h1>
        <p className="subtitle">Smart Medical Claim Portal</p>

        <form onSubmit={handleLogin} autoComplete="off">
          <div className="input-group">
            <input
              type="email"
              className="input-field"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder=" "
              required
              autoComplete="off"
            />
            <label className="input-label">Email Address</label>
          </div>

          <div className="input-group">
            <input
              type="password"
              className="input-field"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder=" "
              required
              autoComplete="new-password"
            />
            <label className="input-label">Password</label>
          </div>

          <button type="submit" className="login-btn">
            Login
          </button>

          <p className="footer-text">
            Don’t have an account? <a href="#">Register Now</a>
          </p>
        </form>
      </div>
    </>
  );
};

export default LoginPage;
