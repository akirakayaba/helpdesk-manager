$(() => {
    // Helper function to show status message
    const showStatus = (message, isSuccess = true) => {
        $("#status")
            .removeClass("d-none alert-success alert-danger")
            .addClass(isSuccess ? "alert-success" : "alert-danger")
            .text(message)
            .fadeIn();

        // Hide status after 3 seconds
        setTimeout(() => {
            $("#status").fadeOut(() => {
                $("#status").addClass("d-none");
            });
        }, 3000);
    };

    // Helper function to generate and open report
    const generateReport = async (type) => {
        try {
            $("#status").addClass("d-none");
            const response = await fetch(`api/${type}report`);

            if (response.ok) {
                const data = await response.json();
                showStatus(data.msg);
                // Open the PDF in a new window
                window.open(`pdfs/${type}report.pdf`, '_blank');
            } else {
                throw new Error(`Error generating ${type} report`);
            }
        } catch (error) {
            showStatus(`Failed to generate report: ${error.message}`, false);
        }
    };

    // Event handler for employee report button
    $("#employeeReportBtn").on("click", async () => {
        await generateReport("employee");
    });

    // Event handler for call report button
    $("#callReportBtn").on("click", async () => {
        await generateReport("call");
    });
});