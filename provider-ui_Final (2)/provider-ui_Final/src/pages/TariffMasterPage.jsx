import React from "react";
import Header from "../components/TariffMaster/Header";
import SearchBar from "../components/TariffMaster/SearchBar";
import CategoryFilter from "../components/TariffMaster/CategoryFilter";
import TariffCard from "../components/TariffMaster/TariffCard";
import AddCategoryModal from "../components/TariffMaster/AddCategoryModal";
import AddProcedureModal from "../components/TariffMaster/AddProcedureModal";
import EditProcedureModal from "../components/TariffMaster/EditProcedureModal";
import ProcedureDetailModal from "../components/TariffMaster/ProcedureDetailModal";
import SavedTariffsPage from "../components/TariffMaster/SavedTariffsPage";
import { useTariff } from "../hooks/useTariff";

const TariffMasterPage = () => {
  const {
    allCategories,
    filteredCategories,
    loading,
    error,
    searchTerm,
    setSearchTerm,
    selectedCat,
    setSelectedCat,
    showAddCat,
    setShowAddCat,
    showAddProc,
    setShowAddProc,
    showEditProc,
    setShowEditProc,
    showDetail,
    setShowDetail,
    showSaved,
    setShowSaved,
    currentCat,
    setCurrentCat,
    currentProc,
    setCurrentProc,
    saved,
    addToSaved,
    removeFromSaved,
    refresh,
  } = useTariff();

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <p className="text-xl text-gray-600">Loading tariffs...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <p className="text-xl text-red-600">Error: {error}</p>
      </div>
    );
  }

  return (
    <div className="bg-gradient-to-br from-blue-50 via-white to-green-50 min-h-screen">
      {/* HEADER */}
      <Header
        savedCount={saved.length}
        onSavedClick={() => setShowSaved(true)}
        onAddCategory={() => setShowAddCat(true)}
      />

      {showSaved ? (
        <SavedTariffsPage
          saved={saved}
          onBack={() => setShowSaved(false)}
          onView={(proc) => {
            setCurrentProc(proc);
            setShowDetail(true);
          }}
          onRemove={removeFromSaved}
        />
      ) : (
        <div className="max-w-8xl mx-auto px-8 py-12">
          {/* SEARCH + FILTER */}
          <div className="space-y-8 mb-12 mt-8">
            <SearchBar value={searchTerm} onChange={setSearchTerm} />
            <CategoryFilter
              categories={allCategories}
              selected={selectedCat}
              onSelect={setSelectedCat}
            />
          </div>

          {/* CATEGORY CARDS */}
          <div className="space-y-12 mt-10 mb-16">
            {filteredCategories.length === 0 ? (
              <div className="text-center py-40">
                <p className="text-xl text-gray-500">No tariffs found.</p>
                <p className="text-sm text-gray-400 mt-3">
                  Try adjusting your search or filter.
                </p>
              </div>
            ) : (
              filteredCategories.map((cat) => (
                <div
                  key={cat.id}
                  className="p-6 bg-white rounded-2xl shadow-sm hover:shadow-md transition-shadow duration-200"
                >
                  <TariffCard
                    cat={cat}
                    searchTerm={searchTerm}
                    saved={saved}
                    onAddProcedure={() => {
                      setCurrentCat(cat);
                      setShowAddProc(true);
                    }}
                    onEditProcedure={(item) => {
                      setCurrentProc(item);
                      setShowEditProc(true);
                    }}
                    onViewProcedure={(proc) => {
                      setCurrentProc(proc);
                      setShowDetail(true);
                    }}
                    refresh={refresh}
                  />
                </div>
              ))
            )}
          </div>
        </div>
      )}

      {/* MODALS */}
      <AddCategoryModal
        isOpen={showAddCat}
        onClose={() => setShowAddCat(false)}
        onSuccess={refresh}
      />
      <AddProcedureModal
        isOpen={showAddProc}
        onClose={() => setShowAddProc(false)}
        cat={currentCat}
        onSuccess={refresh}
      />
      <EditProcedureModal
        isOpen={showEditProc}
        onClose={() => setShowEditProc(false)}
        proc={currentProc}
        onSuccess={refresh}
      />
      <ProcedureDetailModal
        isOpen={showDetail}
        onClose={() => setShowDetail(false)}
        proc={currentProc}
        cat={
          allCategories.find((c) =>
            c.tariffMasters.some((p) => p.id === currentProc?.id)
          ) || currentCat
        }
        saved={saved}
        onSave={addToSaved}
      />
    </div>
  );
};

export default TariffMasterPage;
