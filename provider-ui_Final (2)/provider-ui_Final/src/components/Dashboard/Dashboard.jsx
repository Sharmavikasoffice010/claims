import React, { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

export default function Dashboard() {
  const placeholderTexts = [
    "Search categories...",
    "Search providers...",
    "Search rules...",
    "Search anything...",
  ];

  const [placeholder, setPlaceholder] = useState(placeholderTexts[0]);
  const [searchKey, setSearchKey] = useState("");
  const navigate = useNavigate();

  // Typing effect
  useEffect(() => {
    let phIndex = 0;
    let charIndex = 0;
    let timeout;

    function type() {
      const current = placeholderTexts[phIndex];
      setPlaceholder(current.substring(0, charIndex));
      charIndex++;

      if (charIndex > current.length) {
        timeout = setTimeout(() => {
          charIndex = 0;
          phIndex = (phIndex + 1) % placeholderTexts.length;
          type();
        }, 1200);
      } else {
        timeout = setTimeout(type, 120);
      }
    }

    type();
    return () => clearTimeout(timeout);
  }, []);

  const cards = [
    {
      title: "Providers Info",
      desc: "Manage hospitals, clinics & labs.",
      path: "/providers",
      img: "https://images.unsplash.com/photo-1581093450021-4a7360e9a6b5?w=1600",
    },
    {
      title: "Tariff Master",
      desc: "Manage pricing of procedures.",
      path: "/tariffs",
      img: "https://images.unsplash.com/photo-1556742049-0cfed4f6a45d?w=1600",
    },
    {
      title: "Category",
      desc: "Group rules for adjudication.",
      path: "/category",
      img: "https://images.unsplash.com/photo-1509062522246-3755977927d7?w=1600",
    },
    {
      title: "Rule List",
      desc: "Full list of adjudication rules.",
      path: "/rules",
      img: "https://images.unsplash.com/photo-1454165804606-c3d57bc86b40?w=1600",
    },
    {
      title: "NCCI Rules",
      desc: "Medical coding compliance rules.",
      path: "/ncci",
      img: "https://images.unsplash.com/photo-1581093450021-4a7360e9a6b5?w=1600",
    },
  ];

  return (
    <div className="min-h-screen bg-gradient-to-br from-blue-50 via-white to-purple-50 font-inter px-6 md:px-20 lg:px-32 py-20">
      {/* TITLE */}
      <h1 className="text-4xl font-extrabold text-gray-900 text-center mb-3">
        What do you want to manage?
      </h1>
      <p className="text-center text-gray-600 mb-10 text-base md:text-lg">
        Providers • Tariff • Categories • Rules • NCCI
      </p>

      {/* SEARCH BAR */}
      <div className="w-full flex justify-center sticky top-0 z-40 mb-16">
        <div
          className="backdrop-blur-xl bg-white/50 border border-white/70 rounded-2xl shadow-xl w-full md:w-3/4 lg:w-1/2 flex items-center gap-5 px-7 py-5"
          style={{
            boxShadow: "0 12px 35px rgba(0,0,0,0.12)",
            marginTop: "45px",
          }}
        >
          <input
            type="text"
            placeholder={placeholder}
            value={searchKey}
            onChange={(e) => setSearchKey(e.target.value)}
            className="w-full bg-transparent outline-none font-semibold"
            style={{
              padding: "18px 20px",
              fontSize: "20px",
              color: "#3a3a3a",
              WebkitTextFillColor: "transparent",
              WebkitBackgroundClip: "text",
              backgroundImage: "linear-gradient(90deg,#7c3aed,#a855f7)",
            }}
          />

          <button
            className="p-3 rounded-lg text-white shadow-md flex items-center justify-center"
            style={{
              background: "linear-gradient(90deg,#06b6d4,#7c3aed)",
              margin: "12px",
            }}
          >
            <svg
              xmlns="http://www.w3.org/2000/svg"
              fill="none"
              viewBox="0 0 24 24"
              strokeWidth={2}
              stroke="white"
              className="w-7 h-7"
            >
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                d="M21 21l-4.35-4.35m0 0A7.5 7.5 0 105.65 5.65a7.5 7.5 0 0010.99 10.99z"
              />
            </svg>
          </button>
        </div>
      </div>

      {/* CARD GRID */}
      <div
        className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-14 mt-10"
        style={{ marginTop: "100px" }}
      >
        {cards
          .filter((c) =>
            c.title.toLowerCase().includes(searchKey.toLowerCase())
          )
          .map((card, index) => (
            <div
              key={index}
              onClick={() => navigate(card.path)}
              className="rounded-3x6 overflow-hidden shadow-xl bg-white/80 backdrop-blur-xl border border-white/90 
              transition transform hover:-translate-y-3 hover:scale-[1.05] 
              hover:shadow-2xl cursor-pointer relative duration-500 group"
            >
              {/* SHINE */}
              <div className="absolute inset-0 -left-full bg-gradient-to-r from-transparent via-white/50 to-transparent skew-x-12 transition-all duration-700 group-hover:left-full"></div>

              {/* IMAGE */}
              <img
                src={card.img}
                className="w-full h-56 object-cover border-b border-white/60 p-1"
              />

              {/* CONTENT */}
              <div className="p-8">
                <h3 className="text-2xl font-bold text-gray-900 mb-2">
                  {card.title}
                </h3>
                <p className="text-gray-600 text-base mb-5">{card.desc}</p>

                {/* OPEN BUTTON */}
                <div className="flex justify-end relative overflow-hidden">
                  <div className="absolute inset-0 -left-full bg-gradient-to-r from-transparent via-white/40 to-transparent skew-x-12 transition-all duration-700 group-hover:left-full"></div>

                  <button
                    onClick={(e) => {
                      e.stopPropagation();
                      navigate(card.path);
                    }}
                    className="px-8 py-2 rounded-lg font-semibold border border-green-600 text-green-700 bg-white/70 backdrop-blur-md 
                    relative z-10 transition-all group-hover:bg-green-500 group-hover:text-white"
                    style={{ boxShadow: "0 4px 15px rgba(0,0,0,0.12)" ,padding:"10px",margin:"10px"}}
                  >
                    Open
                  </button>
                </div>
              </div>
            </div>
          ))}
      </div>
    </div>
  );
}
