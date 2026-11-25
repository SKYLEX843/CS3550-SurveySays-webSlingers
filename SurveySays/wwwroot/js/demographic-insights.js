// Daniel Endara Guarderas
// Prameswara Wardhana

// Assignment 9 - Demographic Insights
// Fetches aggregate demographic and survey-answer data from the
// administrator-only API and displays the results using Chart.js.

document.addEventListener("DOMContentLoaded", () => {
    const apiUrl = "/api/v1/demographic-explorer";

    // Dashboard controls.
    const groupingSelect = document.querySelector("#groupingSelect");
    const countrySelect = document.querySelector("#countrySelect");
    const ageRangeSelect = document.querySelector("#ageRangeSelect");
    const educationSelect = document.querySelector("#educationSelect");
    const questionSelect = document.querySelector("#questionSelect");

    const updateDemographicsButton =
        document.querySelector("#updateDemographicsButton");

    const resetFiltersButton =
        document.querySelector("#resetFiltersButton");

    const updateAnswersButton =
        document.querySelector("#updateAnswersButton");

    // Status messages and loading indicators.
    const demographicStatus =
        document.querySelector("#demographicStatus");

    const answerStatus =
        document.querySelector("#answerStatus");

    const demographicLoading =
        document.querySelector("#demographicLoading");

    const answerLoading =
        document.querySelector("#answerLoading");

    const populationDescription =
        document.querySelector("#populationDescription");

    const demographicSummary =
        document.querySelector("#demographicSummary");

    const answerSummary =
        document.querySelector("#answerSummary");

    // Store the currently displayed charts.
    let demographicChart = null;
    let answerChart = null;

    // Store the administrator's selected population.
    let selectedGrouping = "country";
    let selectedCountry = "";
    let selectedAgeRange = "";
    let selectedEducationLevel = "";
    let selectedQuestionId = "";

    // Track requests so older responses cannot overwrite newer selections.
    let demographicRequestNumber = 0;
    let answerRequestNumber = 0;

    // Remember the current demographic selections.
    function updateSelections() {
        selectedGrouping = groupingSelect.value;
        selectedCountry = countrySelect.value;
        selectedAgeRange = ageRangeSelect.value;
        selectedEducationLevel = educationSelect.value;
        selectedQuestionId = questionSelect.value;
    }

    // Request JSON from an API endpoint.
    async function fetchJson(url) {
        const response = await fetch(url);

        if (!response.ok) {
            throw new Error(`Request failed (${response.status}).`);
        }

        return await response.json();
    }

    // Create query-string parameters for the demographic filters.
    function demographicParameters() {
        const parameters = new URLSearchParams();

        parameters.set("grouping", selectedGrouping);

        if (selectedCountry !== "") {
            parameters.set("country", selectedCountry);
        }

        if (selectedAgeRange !== "") {
            parameters.set("ageRange", selectedAgeRange);
        }

        if (selectedEducationLevel !== "") {
            parameters.set("educationLevel", selectedEducationLevel);
        }

        return parameters;
    }

    // Update the description of the selected population.
    function updatePopulationDescription() {
        let description = "Population: ";

        description += selectedCountry || "All countries";

        description += ", ";

        description += selectedAgeRange
            ? `ages ${selectedAgeRange}`
            : "all ages";

        description += ", ";

        description += selectedEducationLevel
            ? educationSelect.options[educationSelect.selectedIndex].textContent.trim()
            : "all education levels";

        populationDescription.textContent = description;
    }

    // Remember colors so filtering does not change a group's appearance.
    const chartColors = new Map();
    const palette = [
        "#0d6efd",
        "#198754",
        "#ffc107",
        "#dc3545",
        "#6f42c1",
        "#20c997"
    ];

    // Use the same color for a label throughout the current dashboard session.
    function groupColor(grouping, label) {
        const key = `${grouping}:${label}`;

        if (!chartColors.has(key)) {
            chartColors.set(key, palette[chartColors.size % palette.length]);
        }

        return chartColors.get(key);
    }

    // Convert education enum names into the existing dropdown labels.
    function displayLabel(grouping, label) {
        if (grouping === "education") {
            for (const option of educationSelect.options) {
                if (option.value === label) {
                    return option.textContent.trim();
                }
            }
        }

        return label;
    }

    // Display a chart using the aggregate labels and counts.
    function createChart(canvasId, labels, counts, existingChart) {
        if (existingChart !== null) {
            existingChart.destroy();
        }

        const canvas = document.querySelector(`#${canvasId}`);
        const isDemographicChart = canvasId === "demographicChart";
        const grouping = isDemographicChart ? selectedGrouping : "answers";
        const textColor = getComputedStyle(canvas).color;

        return new Chart(canvas, {
            type: "bar",
            data: {
                labels: labels.map(label => displayLabel(grouping, label)),
                datasets: [{
                    label: isDemographicChart ? "Number of Users" : "Number of Responses",
                    data: counts,
                    backgroundColor: labels.map(label => groupColor(grouping, label)),
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,

                // Select a demographic group when its chart bar is clicked.
                onClick: (event, elements) => {
                    if (canvasId !== "demographicChart" || elements.length === 0) {
                        return;
                    }

                    const label = labels[elements[0].index];

                    if (grouping === "country") {
                        countrySelect.value = label;
                    } else if (grouping === "age") {
                        ageRangeSelect.value = label;
                    } else if (grouping === "education") {
                        educationSelect.value = label;
                    }

                    groupingSelect.value = grouping;

                    refreshPopulation();
                },

                plugins: {
                    legend: {
                        display: true,
                        labels: {
                            color: textColor
                        }
                    },
                    tooltip: {
                        enabled: true
                    }
                },
                scales: {
                    x: {
                        ticks: {
                            color: textColor
                        }
                    },
                    y: {
                        beginAtZero: true,
                        ticks: {
                            precision: 0,
                            color: textColor
                        }
                    }
                }
            }
        });
    }

    // Display the aggregate demographic distribution.
    async function loadDemographics() {
        updateSelections();
        updatePopulationDescription();

        const requestNumber = ++demographicRequestNumber;

        demographicLoading.hidden = false;
        demographicStatus.textContent = "Loading demographic data...";
        demographicSummary.textContent = "";

        const parameters = demographicParameters();

        try {
            const data = await fetchJson(
                `${apiUrl}/demographics?${parameters.toString()}`
            );

            // Ignore a response if a newer request has started.
            if (requestNumber !== demographicRequestNumber) {
                return;
            }

            if (demographicChart !== null) {
                demographicChart.destroy();
                demographicChart = null;
            }

            if (data.suppressed) {
                demographicStatus.textContent =
                    data.message || "Results suppressed for privacy.";

                return;
            }

            if (data.labels.length === 0) {
                demographicStatus.textContent =
                    data.message || "No demographic data available.";

                return;
            }

            demographicChart = createChart(
                "demographicChart",
                data.labels,
                data.counts,
                demographicChart
            );

            demographicStatus.textContent =
                "Demographic data loaded successfully.";

            // Include the visible counts as text for nonvisual access.
            demographicSummary.textContent = data.labels
                .map((label, index) =>
                    `${displayLabel(selectedGrouping, label)}: ${data.counts[index]}`)
                .join("; ");
        } catch (error) {
            if (requestNumber !== demographicRequestNumber) {
                return;
            }

            demographicStatus.textContent =
                `Unable to load demographics: ${error.message}`;
        } finally {
            if (requestNumber === demographicRequestNumber) {
                demographicLoading.hidden = true;
            }
        }
    }

    // Retrieve approved questions for the question dropdown.
    async function loadQuestions() {
        try {
            const questions = await fetchJson(`${apiUrl}/questions`);

            questionSelect.innerHTML =
                '<option value="">Select a question</option>';

            for (const question of questions) {
                const option = document.createElement("option");

                option.value = question.id;
                option.textContent = question.prompt;

                questionSelect.appendChild(option);
            }

            if (questions.length === 0) {
                answerStatus.textContent =
                    "No approved questions with categorized responses are available.";
            }
        } catch (error) {
            answerStatus.textContent =
                `Unable to load questions: ${error.message}`;
        }
    }

    // Load available countries from privacy-approved aggregate data.
    async function loadCountries() {
        try {
            const data = await fetchJson(
                `${apiUrl}/demographics?grouping=country`
            );

            countrySelect.innerHTML =
                '<option value="">All countries</option>';

            if (data.suppressed) {
                return;
            }

            for (const country of data.labels) {
                const option = document.createElement("option");

                option.value = country;
                option.textContent = country;

                countrySelect.appendChild(option);
            }
        } catch (error) {
            demographicStatus.textContent =
                `Unable to load countries: ${error.message}`;
        }
    }

    // Display categorized survey answers for the selected population.
    async function loadAnswers() {
        updateSelections();

        const requestNumber = ++answerRequestNumber;

        if (answerChart !== null) {
            answerChart.destroy();
            answerChart = null;
        }

        answerSummary.textContent = "";

        if (selectedQuestionId === "") {
            answerStatus.textContent =
                "Please select a survey question.";

            answerLoading.hidden = true;
            return;
        }

        answerLoading.hidden = false;
        answerStatus.textContent = "Loading categorized answers...";

        const parameters = new URLSearchParams();

        parameters.set("questionId", selectedQuestionId);

        if (selectedCountry !== "") {
            parameters.set("country", selectedCountry);
        }

        if (selectedAgeRange !== "") {
            parameters.set("ageRange", selectedAgeRange);
        }

        if (selectedEducationLevel !== "") {
            parameters.set("educationLevel", selectedEducationLevel);
        }

        try {
            const data = await fetchJson(
                `${apiUrl}/question-answers?${parameters.toString()}`
            );

            if (requestNumber !== answerRequestNumber) {
                return;
            }

            if (data.suppressed) {
                answerStatus.textContent =
                    data.message || "Results suppressed for privacy.";

                return;
            }

            if (data.labels.length === 0) {
                answerStatus.textContent =
                    data.message || "No categorized responses available.";

                return;
            }

            answerChart = createChart(
                "answerChart",
                data.labels,
                data.counts,
                answerChart
            );

            answerStatus.textContent =
                "Categorized answers loaded successfully.";

            // Include the visible answer counts as text for nonvisual access.
            answerSummary.textContent = data.labels
                .map((label, index) => `${label}: ${data.counts[index]}`)
                .join("; ");
        } catch (error) {
            if (requestNumber !== answerRequestNumber) {
                return;
            }

            answerStatus.textContent =
                `Unable to load answers: ${error.message}`;
        } finally {
            if (requestNumber === answerRequestNumber) {
                answerLoading.hidden = true;
            }
        }
    }

    // Refresh both charts when the demographic population changes.
    async function refreshPopulation() {
        updateSelections();

        await Promise.all([
            loadDemographics(),
            loadAnswers()
        ]);
    }

    // Apply the current demographic filters.
    updateDemographicsButton.addEventListener("click", refreshPopulation);

    // Keep both charts synchronized when any demographic control changes.
    groupingSelect.addEventListener("change", refreshPopulation);
    countrySelect.addEventListener("change", refreshPopulation);
    ageRangeSelect.addEventListener("change", refreshPopulation);
    educationSelect.addEventListener("change", refreshPopulation);

    // Reset the demographic population to all users.
    resetFiltersButton.addEventListener("click", () => {
        groupingSelect.value = "country";
        countrySelect.value = "";
        ageRangeSelect.value = "";
        educationSelect.value = "";

        refreshPopulation();
    });

    // Update the answer chart when the selected question changes.
    questionSelect.addEventListener("change", loadAnswers);

    updateAnswersButton.addEventListener("click", loadAnswers);

    // Load initial aggregate data without reloading the HTML page.
    async function initializeDashboard() {
        await Promise.all([
            loadCountries(),
            loadQuestions()
        ]);

        await loadDemographics();
    }

    initializeDashboard();
});