$(() => {
    const formatDate = (date) => {
        let d = date ? new Date(Date.parse(date)) : new Date();
        const pad = num => num < 10 ? `0${num}` : num;
        return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
    };

    const buildCallList = (data, useAllData = true) => {
        $("#callList").empty();
        const header = $(`<div class="list-group-item text-white bg-secondary row d-flex" id="status">Call Information</div>
            <div class="list-group-item row d-flex text-center" id="heading">
                <div class="col-4 h4">Date Opened</div>
                <div class="col-4 h4">Employee</div>
                <div class="col-4 h4">Problem</div>
            </div>`);
        header.appendTo($("#callList"));

        if (useAllData) {
            sessionStorage.setItem("allCalls", JSON.stringify(data));
        }

        $(`<button class="list-group-item row d-flex" id="0">...click to add call</button>`).appendTo($("#callList"));

        data.forEach(call => {
            let btn = $(`<button class="list-group-item row d-flex" id="${call.id}">`);
            btn.html(`<div class="col-4">${formatDate(call.dateOpened).replace("T", " ")}</div>
                <div class="col-4">${call.employeeName}</div>
                <div class="col-4">${call.problemDescription}</div>`);
            btn.appendTo($("#callList"));
        });
    };

    const loadData = async () => {
        try {
            const responses = await Promise.all([
                fetch("api/call"),
                fetch("api/employee"),
                fetch("api/problem")
            ]);

            if (responses[0].ok) {
                const calls = await responses[0].json();
                buildCallList(calls);
                $("#status").text("Calls loaded");
            }
            if (responses[1].ok) {
                const employees = await responses[1].json();
                sessionStorage.setItem("allEmployees", JSON.stringify(employees));
            }
            if (responses[2].ok) {
                const problems = await responses[2].json();
                sessionStorage.setItem("allProblems", JSON.stringify(problems));
            }
        } catch (error) {
            $("#status").text("Error: " + error.message);
        }
    };

    const loadDropDowns = (employeeId = -1, problemId = -1, techId = -1) => {
        const employees = JSON.parse(sessionStorage.getItem("allEmployees"));
        const problems = JSON.parse(sessionStorage.getItem("allProblems"));
        const techs = employees.filter(emp => emp.isTech === true);

        $("#ddlEmployees").empty();
        employees.forEach(emp => {
            $("#ddlEmployees").append(`<option value="${emp.id}"> ${emp.lastname}</option>`);
        });

        $("#ddlProblems").empty();
        problems.forEach(prob => {
            $("#ddlProblems").append(`<option value="${prob.id}">${prob.description}</option>`);
        });

        $("#ddlTechs").empty();
        techs.forEach(tech => {
            $("#ddlTechs").append(`<option value="${tech.id}"> ${tech.lastname}</option>`);
        });

        $("#ddlEmployees").val(employeeId);
        $("#ddlProblems").val(problemId);
        $("#ddlTechs").val(techId);
    };

    const clearModalFields = () => {
        $("#ddlEmployees, #ddlProblems, #ddlTechs").val(-1);
        $("#textAreaNotes").val("");
        $("#labelDateOpened, #labelDateClosed").text("");
        $("#checkBoxClose").prop("checked", false);
        sessionStorage.removeItem("call");
        $("#CallModalForm").validate().resetForm();
    };

    const setupForAdd = () => {
        clearModalFields();
        $("#modaltitle").text("Add New Call");
        $("#actionbutton").val("add").text("Add Call");
        $("#deletebutton").hide();
        // Hide individual elements
        $("#closingDate").hide();
        $("#labelDateClosed").hide();
        $("#checkBoxClose").hide();
        $(".form-check-label").hide();  // Hides the "Close Call" label
        $("#labelDateOpened").text(formatDate().replace("T", " "));
        sessionStorage.setItem("dateOpened", formatDate());
        loadDropDowns();
        $("#dialog").hide();
        $("#theModal").modal("show");
        $("#actionbutton").prop("disabled", true);
    };

    const setupForUpdate = (call) => {
        clearModalFields();
        $("#modaltitle").text("Update Call");
        $("#actionbutton").val("update").text("Update Call").show();
        $("#deletebutton").show();
        $("#labelDateClosed").parent().parent().show();
        $("#checkBoxClose").parent().parent().parent().show();
        $("#checkBoxClose").prop("checked", !call.openStatus);
        $("#labelDateOpened").text(formatDate(call.dateOpened).replace("T", " "));
        $("#closingDate").show();
        $("#labelDateClosed").show();
        $("#checkBoxClose").show();
        $(".form-check-label").show();  // Hides the "Close Call" label
        sessionStorage.setItem("dateOpened", formatDate(call.dateOpened));

        if (call.dateClosed) {
            $("#labelDateClosed").text(formatDate(call.dateClosed).replace("T", " "));
            sessionStorage.setItem("dateClosed", formatDate(call.dateClosed));
            enableFormElements(false);
            $("#actionbutton").hide();
        } else {
            $("#labelDateClosed").text("");
            sessionStorage.removeItem("dateClosed");
            enableFormElements(true);
        }

        $("#textAreaNotes").val(call.notes);
        loadDropDowns(call.employeeId, call.problemId, call.techId);
        sessionStorage.setItem("call", JSON.stringify(call));
        $("#dialog").hide();
        $("#theModal").modal("show");
        $("#actionbutton").prop("disabled", !$("#CallModalForm").valid());
    };

    const enableFormElements = (enable) => {
        $("#ddlEmployees, #ddlProblems, #ddlTechs, #textAreaNotes, #checkBoxClose")
            .prop("disabled", !enable);
    };

    $("#CallModalForm").validate({
        rules: {
            ddlEmployees: { required: true },
            ddlProblems: { required: true },
            ddlTechs: { required: true },
            textAreaNotes: { required: true, maxlength: 250 }
        },
        messages: {
            ddlEmployees: "Please select an employee",
            ddlProblems: "Please select a problem",
            ddlTechs: "Please select a technician",
            textAreaNotes: {
                required: "Notes are required",
                maxlength: "Notes cannot exceed 250 characters"
            }
        },
        errorElement: "div",
        errorClass: "error"
    });

    document.addEventListener("keyup", e => {
        $("#modalstatus").removeClass(); // remove any existing css on div

        if ($("#CallModalForm").valid()) {
            // Form is valid - update status and enable button
            $("#modalstatus").attr("class", "badge bg-teal");
            $("#modalstatus").text("data entered is valid");
            $("#actionbutton").prop("disabled", false);
        }
        else {
            // Form has errors - update status and disable button
            $("#modalstatus").attr("class", "badge bg-orange");
            $("#modalstatus").text("fix errors");
            $("#actionbutton").prop("disabled", true);
        }
    });

    $("#ddlEmployees, #ddlProblems, #ddlTechs, #textAreaNotes").on("change", function () {
        if ($("#CallModalForm").valid()) {
            $("#modalstatus").attr("class", "badge bg-teal");
            $("#modalstatus").text("data entered is valid");
            $("#actionbutton").prop("disabled", false);
        }
        else {
            $("#modalstatus").attr("class", "badge bg-orange");
            $("#modalstatus").text("fix errors");
            $("#actionbutton").prop("disabled", true);
        }
    });

    // Fixed click handler for the call list
    $("#callList").on("click", "button", function (e) {
        if (!e) e = window.event;
        let id = $(this).attr("id");
        if (id === "0") {
            setupForAdd();
        } else if (id !== "status" && id !== "heading") {
            const allCalls = JSON.parse(sessionStorage.getItem("allCalls"));
            const selectedCall = allCalls.find(c => c.id === parseInt(id));
            if (selectedCall) {
                setupForUpdate(selectedCall);
            }
        }
    });

    // Delete related handlers
    $("#dialog").hide();
    $("#deletebutton").on("click", () => $("#dialog").show());
    $("#nobutton").on("click", () => {
        $("#dialog").hide();
    });

    $("#yesbutton").on("click", async () => {
        const call = JSON.parse(sessionStorage.getItem("call"));
        try {
            const response = await fetch(`api/call/${call.id}`, {
                method: "DELETE",
                headers: { "Content-Type": "application/json" }
            });
            if (response.ok) {
                const data = await response.json();
                await loadData();
                $("#dialog").hide();
                $("#theModal").modal("hide");
                $("#status").text(data.msg);
            }
        } catch (error) {
            $("#status").text("Error deleting call: " + error.message);
        }
    });

    $("#checkBoxClose").on("click", () => {
        if ($("#checkBoxClose").is(":checked")) {
            $("#labelDateClosed").text(formatDate().replace("T", " "));
            sessionStorage.setItem("dateClosed", formatDate());
        } else {
            $("#labelDateClosed").text("");
            sessionStorage.removeItem("dateClosed");
        }
    });

    $("#actionbutton").on("click", async () => {
        if (!$("#CallModalForm").valid()) {
            $("#status").text("Please correct form errors");
            return;
        }

        let call = {
            employeeId: parseInt($("#ddlEmployees").val()),
            problemId: parseInt($("#ddlProblems").val()),
            techId: parseInt($("#ddlTechs").val()),
            dateOpened: sessionStorage.getItem("dateOpened"),
            dateClosed: sessionStorage.getItem("dateClosed"),
            openStatus: !$("#checkBoxClose").is(":checked"),
            notes: $("#textAreaNotes").val()
        };

        try {
            if ($("#actionbutton").val() === "update") {
                const existingCall = JSON.parse(sessionStorage.getItem("call"));
                call.id = existingCall.id;
                call.timer = existingCall.timer;

                const response = await fetch("api/call", {
                    method: "PUT",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(call)
                });

                if (response.ok) {
                    const data = await response.json();
                    await loadData();
                    $("#theModal").modal("hide");
                    $("#status").text(data.msg + " - Calls Loaded");
                }
            } else {
                const response = await fetch("api/call", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(call)
                });

                if (response.ok) {
                    const data = await response.json();
                    await loadData();
                    $("#theModal").modal("hide");
                    $("#status").text(data.msg + " - Calls Loaded");
                }
            }
        } catch (error) {
            $("#status").text("Error: " + error.message);
        }
    });

    // Search functionality
    $("#srch").on("keyup", () => {
        const allCalls = JSON.parse(sessionStorage.getItem("allCalls"));
        const filteredCalls = allCalls.filter(call =>
            call.employeeName.toLowerCase().includes($("#srch").val().toLowerCase())
        );
        buildCallList(filteredCalls, false);
    });

    // Initial load
    loadData();
});