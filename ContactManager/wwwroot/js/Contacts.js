document.addEventListener("DOMContentLoaded", () => {
    const table = document.getElementById("contactsTable");
    if (!table) return;

    const tbody = table.querySelector("tbody");

    const nameInput = document.getElementById("filterName");
    const phoneInput = document.getElementById("filterPhone");
    const marriedSelect = document.getElementById("filterMarried");
    const salaryMinInput = document.getElementById("filterSalaryMin");
    const salaryMaxInput = document.getElementById("filterSalaryMax");

    const toNum = (v) => {
        const s = String(v ?? "").trim();
        if (!s) return null;
        const n = Number(s.replace(",", "."));
        return Number.isFinite(n) ? n : null;
    };

    function apply() {
        const qName = (nameInput?.value ?? "").trim().toLowerCase();
        const qPhone = (phoneInput?.value ?? "").trim().toLowerCase();
        const qMarried = marriedSelect?.value ?? "";
        const minSalary = toNum(salaryMinInput?.value);
        const maxSalary = toNum(salaryMaxInput?.value);

        for (const tr of tbody.rows) {
            const name = tr.querySelector('[data-field="Name"]')?.textContent?.trim().toLowerCase() ?? "";
            const phone = tr.querySelector('[data-field="Phone"]')?.textContent?.trim().toLowerCase() ?? "";
            const married = tr.querySelector('[data-field="Married"]')?.textContent?.trim().toLowerCase() ?? "";
            const salaryText = tr.querySelector('[data-field="Salary"]')?.textContent?.trim() ?? "";
            const salary = toNum(salaryText) ?? 0;

            const ok =
                (!qName || name.includes(qName)) &&
                (!qPhone || phone.includes(qPhone)) &&
                (!qMarried || married === qMarried) &&
                (minSalary === null || salary >= minSalary) &&
                (maxSalary === null || salary <= maxSalary);

            tr.hidden = !ok;
        }
    }

    nameInput?.addEventListener("input", apply);
    phoneInput?.addEventListener("input", apply);
    salaryMinInput?.addEventListener("input", apply);
    salaryMaxInput?.addEventListener("input", apply);
    marriedSelect?.addEventListener("change", apply);

    apply();
});
