const searchRoute = "/api/Drug/search";

const searchForm = document.getElementById("search-form");
const drugNameInput = document.getElementById("drug-name");
const errorMessage = document.getElementById("error-message");
const results = document.getElementById("results");
const resultName = document.getElementById("result-name");
const resultManufacturer = document.getElementById("result-manufacturer");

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

    try {
        
        const response = await fetch(`${searchRoute}?drugName=${encodeURIComponent(drugName)}`);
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