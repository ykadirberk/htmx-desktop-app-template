// This function is triggered by the button click in your HTML
function showAlert() {
    // 1. Show a standard browser alert
    alert("Hello from JavaScript! Your local Web API is serving files correctly.");

    // 2. Dynamically add a success message to the page
    let statusParagraph = document.getElementById("statusMessage");
    
    // If the paragraph doesn't exist yet, create it
    if (!statusParagraph) {
        statusParagraph = document.createElement("p");
        statusParagraph.id = "statusMessage";
        
        // Find the box and append the new paragraph to it
        const box = document.querySelector(".box");
        box.appendChild(statusParagraph);
    }

    // Update the text
    statusParagraph.innerText = "JavaScript executed successfully at " + new Date().toLocaleTimeString();
}

async function getSystemInfo() {
    try {
        // Fetch JSON from your local C# API
        const response = await fetch('/api/system-info');
        const data = await response.json();
        
        // Show the result
        alert(`Machine: ${data.machineName}\nMemory: ${data.memoryAllocated}`);
        
    } catch (error) {
        console.error("Failed to reach the local API:", error);
        alert("Failed to fetch data. Check the console.");
    }
}