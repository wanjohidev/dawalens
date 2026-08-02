const apiSearchPath = "/api/Drug/search";
const apiCreatePdfPath = "/api/Drug/createpdf";
const apiGetPdfPath = "/api/Drug/getpdf";
const apiSendEmailPath = "/api/Drug/sendemail";

const searchForm = document.getElementById("search-form");
const drugNameInput = document.getElementById("drug-name");

const loadingMessage = document.getElementById("loading-message");
const errorMessage = document.getElementById("error-message");

const emailBtn = document.getElementById("email-btn");

const results = document.getElementById("results");
const resultName = document.getElementById("result-name");
const resultManufacturer = document.getElementById("result-manufacturer");

const emailDialog = document.getElementById("email-dialog");

const pdfLoadingMessage = document.getElementById("pdf-loading-message");
const pdfPreview = document.getElementById("pdf-preview");

const emailInput = document.getElementById("email");
const confirmSendBtn = document.getElementById("confirm-send");
const cancelSendBtn = document.getElementById("cancel-send");

const sendError = document.getElementById("send-error");
const sendSuccess = document.getElementById("send-success");

let currentDrugName = "";

// search functionality
searchForm.addEventListener("submit", async (event) => {

    event.preventDefault();

    const drugName = drugNameInput.value.trim();
    if (!drugName) {
        alert("Please enter a drug name.");
        return;
    }
        
    errorMessage.hidden = true;
    results.hidden = true;

    loadingMessage.textContent = "Searching OpenFDA...";
    loadingMessage.hidden = false;

    try {
        
        const response = await fetch(`${apiSearchPath}?drugName=${encodeURIComponent(drugName)}`);
        console.log(response);

        if (!response.ok){
            errorMessage.textContent = (response.status === 404)
                ? `No results found for ${drugName}.`
                : "Something went wrong. Please try again.";
            errorMessage.hidden = false;
            return;
        }

        const drugResult = await response.json();
        showResultDetails(drugResult);

    } catch {
        
        errorMessage.textContent = "Couldn't reach the server.";
        errorMessage.hidden = false;

    } finally {
        loadingMessage.hidden = true;
    }

});

// show results functionality
function showResultDetails(drugResult) {
    
    resultName.textContent = drugResult.genericName || "Unknown drug";
    resultManufacturer.textContent = drugResult.manufacturer
                    ? `Manufacturer: ${drugResult.manufacturer}`
                    : "";

    const elements = document.querySelectorAll("[data-field]");

    elements.forEach((el) => {
        el.textContent = drugResult[el.dataset.field] || "Not specified for this drug.";
    });

    results.hidden = false;
}

// open modal & load preview functionality
emailBtn.addEventListener("click", async () => {
    currentDrugName = drugNameInput.value.trim();

    sendError.hidden = true;
    sendSuccess.hidden = true;

    pdfLoadingMessage.hidden = false;
    pdfLoadingMessage.textContent = "Preparing PDF Preview...";
    emailBtn.disabled = true;

    emailInput.value = "";

    const response = await fetch(`${apiCreatePdfPath}?drugName=${encodeURIComponent(currentDrugName)}`, 
    { method: "POST" }
    );

    if (!response.ok){
        alert("Couldn't generate PDF Preview");
        return;
    }

    pdfLoadingMessage.hidden = true;
    emailBtn.disabled = false;

    const blob = await response.blob();
    pdfPreview.src = URL.createObjectURL(blob);

    emailDialog.showModal();
});

// confirm & cancel send functionality
cancelSendBtn.addEventListener("click", () => {
    emailDialog.close();
});

confirmSendBtn.addEventListener("click", async () => {
    const emailAddress = emailInput.value.trim();
    
    sendError.hidden = true;
    sendSuccess.hidden = true;

    if (!emailAddress || emailAddress.length === 0) {
        return;
    }
    confirmSendBtn.setAttribute("aria-busy", "true");
    confirmSendBtn.disabled = true;

    try {
        const response = await fetch(`${apiSendEmailPath}?drugName=${encodeURIComponent(currentDrugName)}&email=${encodeURIComponent(emailAddress)}`,
        { method: "POST" }
        );

        if (!response.ok) {
            const errorText = await response.text();
            sendError.textContent = errorText || "Failed to send email";
            sendError.hidden = true;
            return;
        }

        sendSuccess.textContent = "Sent! Check your email.";
        sendSuccess.hidden = false;
        
    } catch (error) {
        sendError.textContent = "Couldn't reach the server.";
        sendError.hidden = false;

    } finally {
        confirmSendBtn.removeAttribute("aria-busy");
        confirmSendBtn.disabled = false;

    }
});