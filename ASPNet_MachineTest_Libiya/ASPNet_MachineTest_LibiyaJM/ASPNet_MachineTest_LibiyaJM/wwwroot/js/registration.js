(() => {
    const tableBody = document.querySelector("#qualificationTable tbody");
    const addBtn = document.getElementById("addQualification");

    const buildRow = (index) => {
        return `
        <tr class="qualification-row">
            <td>
                <input name="Qualifications[${index}].CourseName" class="form-control" required />
            </td>
            <td>
                <input name="Qualifications[${index}].University" class="form-control" required />
            </td>
            <td>
                <input name="Qualifications[${index}].YearOfPassing" class="form-control" type="number" min="1900" max="2100" required />
            </td>
            <td>
                <input name="Qualifications[${index}].Percentage" class="form-control" type="number" min="0" max="100" step="0.01" required />
            </td>
            <td class="text-center">
                <button type="button" class="btn btn-outline-danger btn-sm remove-qualification">Remove</button>
            </td>
        </tr>`;
    };

    const reindexRows = () => {
        const rows = tableBody.querySelectorAll(".qualification-row");
        rows.forEach((row, idx) => {
            row.querySelectorAll("input").forEach((input) => {
                const field = input.name.substring(input.name.lastIndexOf(".") + 1);
                input.name = `Qualifications[${idx}].${field}`;
            });
        });
    };

    addBtn?.addEventListener("click", () => {
        const index = tableBody.querySelectorAll(".qualification-row").length;
        tableBody.insertAdjacentHTML("beforeend", buildRow(index));
        reparseValidation();
    });

    tableBody?.addEventListener("click", (event) => {
        const target = event.target;
        if (target instanceof HTMLElement && target.classList.contains("remove-qualification")) {
            const rows = tableBody.querySelectorAll(".qualification-row");
            if (rows.length > 1) {
                target.closest("tr")?.remove();
                reindexRows();
                reparseValidation();
            } else {
                alert("At least one qualification is required.");
            }
        }
    });

    const reparseValidation = () => {
        const form = $("#registrationForm");
        form.removeData("validator");
        form.removeData("unobtrusiveValidation");
        $.validator.unobtrusive.parse(form);
    };

    $(function () {
        reparseValidation();
    });
})();

