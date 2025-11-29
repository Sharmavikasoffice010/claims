// // src/App.jsx
// import React from "react";
// import {
//   BrowserRouter,
//   Routes,
//   Route,
//   Navigate,
// } from "react-router-dom";
// import CommonHeader from "./components/CommonHeader";
// import Layout from "./components/Layout";
// import LoginPage from "./pages/LoginPage";
// import ProviderList from "./components/ProviderInfo/ProviderList";
// import TariffMasterPage from "./pages/TariffMasterPage";
// import Modal from "react-modal";
// import "./styles/Provider_SCSS/main.scss";
// import DashboardPage from "./pages/DashboardPage";
// Modal.setAppElement("#root");

// const PrivateRoute = ({ children }) => {
//   const isLoggedIn = localStorage.getItem("isLoggedIn") === "true";
//   return isLoggedIn ? children : <Navigate to="/login" replace />;
// };

// // Naya Component — Sirf logged-in users ko Header + Layout dikhao
// const ProtectedLayout = ({ children }) => (
//   <>
//     <CommonHeader />   {/* ← Sirf yahan dikhega */}
//     <Layout>{children}</Layout>
//   </>
// );

// function App() {
//   return (
//     <BrowserRouter>
//       <Routes>
//         {/* LOGIN PAGE — Header & Sidebar Nahi Dikhega */}
//         <Route path="/login" element={<LoginPage />} />

//         {/* SAB PRIVATE PAGES — Header + Sidebar + Content */}
//         <Route
//           path="/*"
//           element={
//             <PrivateRoute>
//               <ProtectedLayout>
//                 <Routes>
//                   <Route path="/" element={<ProviderList />} />
//                   <Route path="/tariffs" element={<TariffMasterPage />} />
//                 <Route path="/dash" element={<DashboardPage />} />
//                 </Routes>
//               </ProtectedLayout>
//             </PrivateRoute>
//           }
//         />

//         {/* Default redirect */}
//         <Route path="*" element={<Navigate to="/login" replace />} />
//       </Routes>
//     </BrowserRouter>
//   );
// }

// export default App;

// src/App.jsx
import React from "react";
import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import CommonHeader from "./components/CommonHeader"; // ← SAME
import Layout from "./components/Layout"; // ← SAME
import LoginPage from "./pages/LoginPage";
import ProviderList from "./components/ProviderInfo/ProviderList";
import TariffMasterPage from "./pages/TariffMasterPage";
import Modal from "react-modal";
import "./styles/Provider_SCSS/main.scss";
import ClaimsRefPage from "./pages/ClaimsRefPage";
import DashboardPage from "./pages/DashboardPage"; // ← SAME

Modal.setAppElement("#root");

const PrivateRoute = ({ children }) => {
  const isLoggedIn = localStorage.getItem("isLoggedIn") === "true";
  return isLoggedIn ? children : <Navigate to="/login" replace />;
};

// Sirf Header wala (Dashboard ke liye)
const HeaderOnly = ({ children }) => (
  <>
    <CommonHeader />
    <div
      style={{
        padding: "35px",
        backgroundColor: "#ffffff",
        minHeight: "calc(100vh - 70px)",
        overflowY: "auto",
      }}
    >
      {children}
    </div>
  </>
);

// Header + Sidebar wala (baaki pages ke liye)
const FullLayout = ({ children }) => (
  <>
    <CommonHeader />
    <Layout>{children}</Layout>
  </>
);

function App() {
  return (
    <BrowserRouter>
      <Routes>
        {/* LOGIN PAGE */}
        <Route path="/login" element={<LoginPage />} />

        {/* DASHBOARD → Sirf Header (No Sidebar) */}
        <Route
          path="/"
          element={
            <PrivateRoute>
              <HeaderOnly>
                <DashboardPage />
              </HeaderOnly>
            </PrivateRoute>
          }
        />

        {/* BAQI PAGES → Header + Sidebar */}
        <Route
          path="/*"
          element={
            <PrivateRoute>
              <FullLayout>
                <Routes>
                  <Route path="/providers" element={<ProviderList />} />
                  <Route path="/tariffs" element={<TariffMasterPage />} />
                      <Route path="/Category" element={<ClaimsRefPage />} />
                  <Route path="/dash" element={<DashboardPage />} />{" "}
                  {/* Optional */}
                  <Route
                    path="*"
                    element={
                      <div className="text-center text-3xl mt-40">
                        404 - Page Not Found
                      </div>
                    }
                  />
                </Routes>
              </FullLayout>
            </PrivateRoute>
          }
        />

        {/* Default redirect */}
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
