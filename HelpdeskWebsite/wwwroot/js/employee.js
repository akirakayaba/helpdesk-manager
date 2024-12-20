// Main jQuery routine that executes when page loads
$(() => {
    // Retrieves all employees and departments from the server
    // Updates UI with employee list and stores department data in session storage
    const getAll = async (msg) => {
        try {
            $("#employeeList").text("Finding Employee Information...");
            let response = await fetch(`api/employee`);
            if (response.ok) {
                let payload = await response.json();
                buildEmployeeList(payload);
                msg === "" ?
                    $("#status").text("Employees Loaded") : $("#status").text(`${msg} - Employees Loaded`);
            } else if (response.status !== 404) {
                let problemJson = await response.json();
                errorRtn(problemJson, response.status);
            } else {
                $("#status").text("no such path on server");
            }

            // Fetch and store department data
            response = await fetch(`api/department`);
            if (response.ok) {
                let deps = await response.json();
                sessionStorage.setItem("alldepartments", JSON.stringify(deps));
            } else if (response.status !== 404) {
                let problemJson = await response.json();
                errorRtn(problemJson, response.status);
            } else {
                $("#status").text("no such path on server");
            }
        } catch (error) {
            $("#status").text(error.message);
        }
    };

    // Builds HTML employee list with header and add button
    // Stores employee data in session storage
    const buildEmployeeList = (data, usealldata = true) => {
        $("#employeeList").empty();
        div = $(`<div class="list-group-item text-white bg-secondary row d-flex" id="status">Employee Info</div>
       <div class= "list-group-item row d-flex text-center" id="heading">
       <div class="col-4 h4">Title</div>
       <div class="col-4 h4">First</div>
       <div class="col-4 h4">Last</div>
       </div>`);
        div.appendTo($("#employeeList"));
        usealldata ? sessionStorage.setItem("allEmployees", JSON.stringify(data)) : null;
        btn = $(`<button class="list-group-item row d-flex" id="0">...click to add employee</button>`);
        btn.appendTo($("#employeeList"));
        data.forEach(emp => {
            btn = $(`<button class="list-group-item row d-flex" id="${emp.id}">`);
            btn.html(`<div class="col-4" id="employeetitle${emp.id}">${emp.title}</div>
           <div class="col-4" id="employeefname${emp.id}">${emp.firstname}</div>
           <div class="col-4" id="employeelastname${emp.id}">${emp.lastname}</div>`);
            btn.appendTo($("#employeeList"));
        });
    };

    document.addEventListener("keyup", e => {
        $("#modalstatus").removeClass(); // remove any existing css on div

        if ($("#EmployeeModalForm").valid()) {
            // Form is valid - update status and enable button
            $("#modalstatus").attr("class", "badge bg-teal"); // green
            $("#modalstatus").text("data entered is valid");
            $("#actionbutton").prop("disabled", false); // enable the action button
        }
        else {
            // Form has errors - update status and disable button
            $("#modalstatus").attr("class", "badge bg-orange"); // red
            $("#modalstatus").text("fix errors");
            $("#actionbutton").prop("disabled", true); // disable the action button
        }
    });

    $("#EmployeeModalForm").validate({
        rules: {
            TextBoxTitle: { maxlength: 4, required: true, validTitle: true },
            TextBoxFirstname: { maxlength: 25, required: true },
            TextBoxLastname: { maxlength: 25, required: true },
            TextBoxEmail: { maxlength: 40, required: true, email: true },
            TextBoxPhone: { maxlength: 15, required: true }
        },
        errorElement: "div",
        messages: {
            TextBoxTitle: {
                required: "required 1-4 chars.", maxlength: "required 1-4 chars.", validTitle: "Mr. Ms. Mrs. or Dr."
            },
            TextBoxFirstname: {
                required: "required 1-25 chars.", maxlength: "required 1-25 chars."
            },
            TextBoxLastname: {
                required: "required 1-25 chars.", maxlength: "required 1-25 chars."
            },
            TextBoxPhone: {
                required: "required 1-15 chars.", maxlength: "required 1-15 chars."
            },
            TextBoxEmail: {
                required: "required 1-40 chars.", maxlength: "required 1-40 chars.", email: "need valid email format"
            }
        }
    }); //StudentModalForm.validate

    $.validator.addMethod("validTitle", (value) => { //custome rule
        return (value === "Mr." || value === "Ms." || value === "Mrs." || value === "Dr.");
    }, ""); //.validator.addMethod

    // Click handler for employee list
    // Determines if add or update operation is needed
    $("#employeeList").on('click', (e) => {
        if (!e) e = window.event;
        let id = e.target.parentNode.id;
        if (id === "employeeList" || id === "") {
            id = e.target.id;
        }
        if (id !== "status" && id !== "heading") {
            let data = JSON.parse(sessionStorage.getItem("allEmployees"));
            id === "0" ? setupForAdd() : setupForUpdate(id, data);
        } else {
            return false;
        }
    });

    // Updates existing employee record
    // Sends PUT request to server with updated employee data
    const update = async (e) => {
        try {
            let emp = JSON.parse(sessionStorage.getItem("employee"));
            emp.title = $("#TextBoxTitle").val();
            emp.firstname = $("#TextBoxFirst").val();
            emp.lastname = $("#TextBoxSurname").val();
            emp.email = $("#TextBoxEmail").val();
            emp.phoneno = $("#TextBoxPhone").val();
            emp.departmentId = parseInt($("#ddlDepartments").val());

            if (sessionStorage.getItem("picture") !== null)
                emp.staffPicture64 = sessionStorage.getItem("picture");

            let response = await fetch("api/employee", {
                method: "PUT",
                headers: { "Content-Type": "application/json; charset=utf-8" },
                body: JSON.stringify(emp),
            });

            if (response.ok) {
                let payload = await response.json();
                getAll(payload.msg);
            } else if (response.status !== 404) {
                let problemJson = await response.json();
                errorRtn(problemJson, response.status);
            } else {
                $("#status").text("no such path on server");
            }
        } catch (error) {
            $("#status").text(error.message);
            console.table(error);
        }
        $("#theModal").modal("toggle");
    };

    // Clears modal form fields and removes employee from session storage
    const clearModalFields = () => {
        loadDepartmentDDL(-1);
        $("#TextBoxTitle").val("");
        $("#TextBoxFirst").val("");
        $("#TextBoxSurname").val("");
        $("#TextBoxEmail").val("");
        $("#TextBoxPhone").val("");
        $("#ddlDepartments").val("");
        sessionStorage.removeItem("employee");
        sessionStorage.removeItem("picture");
        $("#uploadstatus").text("");
        $("#imageHolder").html("");
        $("#uploader").val("");

        $("#theModal").modal("toggle");
        let validator = $("#EmployeeModalForm").validate();
        validator.resetForm();

    };

    // Sets up modal for adding new employee
    const setupForAdd = () => {
        $("#actionbutton").val("add");
        $("#modaltitle").html("<h4>Add employee</h4>");
        $("#theModal").modal("toggle");
        $("#modalstatus").text("add new employee");
        $("#theModalLabel").text("Add");
        clearModalFields();
        $("#deletebutton").hide();
        $("#dialog").hide();
        $("#actionbutton").prop("disabled", true); // Start with button disabled
    };

    // Sets up modal for updating existing employee
    // Populates form with employee data
    const setupForUpdate = (id, data) => {
        $("#actionbutton").val("update");
        $("#modaltitle").html("<h4>Update employee</h4>");
        clearModalFields();
        data.forEach(employee => {
            if (employee.id === parseInt(id)) {
                $("#TextBoxTitle").val(employee.title);
                $("#TextBoxFirst").val(employee.firstname);
                $("#TextBoxSurname").val(employee.lastname);
                $("#TextBoxEmail").val(employee.email);
                $("#TextBoxPhone").val(employee.phoneno);
                $("#ddlDepartments").val(employee.departmentId);
                sessionStorage.setItem("employee", JSON.stringify(employee));
                $("#modalstatus").text("update data");
                $("#theModal").modal("toggle");
                $("#theModalLabel").text("Update");
                loadDepartmentDDL(employee.departmentId);
                $("#imageHolder").html(`<img height="120" width="110" src="data:img/png;base64,${employee.staffPicture64}" />`);
            }
        });
        $("#deletebutton").show();
        $("#dialog").hide();
        // Check initial form validity and set button state
        $("#actionbutton").prop("disabled", !$("#EmployeeModalForm").valid());
    };

    // Adds new employee record
    // Sends POST request to server with new employee data
    const add = async () => {
        try {
            let emp = {};
            emp.title = $("#TextBoxTitle").val();
            emp.firstname = $("#TextBoxFirst").val();
            emp.lastname = $("#TextBoxSurname").val();
            emp.email = $("#TextBoxEmail").val();
            emp.phoneno = $("#TextBoxPhone").val();
            emp.departmentId = parseInt($("#ddlDepartments").val());
            emp.id = -1;
            emp.timer = null;
            emp.staffPicture64 = sessionStorage.getItem("picture");

            let response = await fetch("api/employee", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json; charset=utf-8"
                },
                body: JSON.stringify(emp)
            });
            if (response.ok) {
                let data = await response.json();
                getAll(data.msg);
            } else if (response.status !== 404) {
                let problemJson = await response.json();
                errorRtn(problemJson, response.status);
            } else {
                $("#status").text("no such path on server");
            }
        } catch (error) {
            $("#status").text(error.message);
        }
        $("#theModal").modal("toggle");
    };

    // Deletes employee record
    // Sends DELETE request to server
    const _delete = async () => {
        let employee = JSON.parse(sessionStorage.getItem("employee"));
        try {
            let response = await fetch(`api/employee/${employee.id}`, {
                method: 'DELETE',
                headers: { 'Content-Type': 'application/json; charset=utf-8' }
            });
            if (response.ok) {
                let data = await response.json();
                getAll(data.msg);
            } else {
                $('#status').text(`Status - ${response.status}, Problem on delete server side, see server console`);
            }
            $('#theModal').modal('toggle');
        } catch (error) {
            $('#status').text(error.message);
        }
    };

    // Event handlers for delete confirmation dialog
    $("#dialog").hide();
    $("#deletebutton").on("click", () => {
        $("#dialog").show();
    });
    $("#yesbutton").on("click", () => {
        _delete();
    });
    $("#nobutton").on("click", () => {
        $("#dialog").hide();
        $("#status").text("Delete action canceled");
    });

    // Event handler for add/update button
    $("#actionbutton").on("click", () => {
        $("#actionbutton").val() === "update" ? update() : add();
    });
    // Initial load of employees
    getAll("");

    // Populates department dropdown list from session storage
    const loadDepartmentDDL = (empdep) => {
        html = '';
        $('#ddlDepartments').empty();
        let alldepartments = JSON.parse(sessionStorage.getItem('alldepartments'));
        console.log(alldepartments);
        alldepartments.forEach((dep) => { html += `<option value="${dep.id}">${dep.departmentName}</option>` });
        $('#ddlDepartments').append(html);
        $('#ddlDepartments').val(empdep);
    };

    $("#srch").on("keyup", () => {
        let alldata = JSON.parse(sessionStorage.getItem("allEmployees"));
        let filtereddata = alldata.filter((stu) => stu.lastname.match(new RegExp($("#srch").val(), 'i')));
        buildEmployeeList(filtereddata, false);
    }); // srch keyup

    $("input:file").on("change", () => {
        try {
            const reader = new FileReader();
            const file = $("#uploader")[0].files[0];
            $("#uploadstatus").text("");
            file ? reader.readAsBinaryString(file) : null;
            reader.onload = (readerEvt) => {
                // get binary data then convert to encoded string
                const binaryString = reader.result;
                const encodedString = btoa(binaryString);
                // store the picture in session storage
                sessionStorage.setItem('picture', encodedString);
                // update the image preview
                $("#imageHolder").html(`<img height="120" width="110" src="data:img/png;base64,${encodedString}" />`);
                $("#uploadstatus").text("retrieved local pic");
            };
        } catch (error) {
            $("#uploadstatus").text("pic upload failed")
        }
    });
});