#include <RE/T/TESFormUtil.h>
#include <RE/T/TESValueForm.h>

// The pinned TESValueForm.cpp calls this template with only its declaration visible.
// Supply the specialization from CommonLib's own definition when linking SetFormValue.
template RE::TESValueForm* RE::TESForm::As<RE::TESValueForm>() noexcept;
