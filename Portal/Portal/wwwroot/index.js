// API base URL - adjust this to match your server
const API_BASE = 'https://localhost:7059/api';

/**
 * Initialize the application when the page loads
 * - Updates the login status display
 * - Attaches event listeners to buttons
 */
window.onload = function () {
    attachEventListeners();
    updateLoginStatus();
};

/**
 * Attach event listeners to all interactive buttons
 */
function attachEventListeners() {
    // Login button
    const loginButton = document.getElementById('loginButton');
    if (loginButton) {
        loginButton.addEventListener('click', login);
    }

    // Get Quote button
    const getQuoteButton = document.getElementById('getQuoteButton');
    if (getQuoteButton) {
        getQuoteButton.addEventListener('click', getQuote);
    }

    // Logout button
    const logoutButton = document.getElementById('logoutButton');
    if (logoutButton) {
        logoutButton.addEventListener('click', logout);
    }

    // Allow Enter key to submit login
    const passwordInput = document.getElementById('password');
    if (passwordInput) {
        passwordInput.addEventListener('keypress', function (event) {
            if (event.key === 'Enter') {
                login();
            }
        });
    }
}

/**
 * Update the login status display based on whether a token exists
 * Changes the text and color of the status indicator
 */
function updateLoginStatus() {
    const token = localStorage.getItem('authToken');
    const statusText = document.getElementById('statusText');

    if (token) {
        statusText.textContent = 'Logged In';
        statusText.style.color = 'green';
    } else {
        statusText.textContent = 'Not Logged In';
        statusText.style.color = 'red';
    }
}

/**
 * Handle user login
 * Sends credentials to the server and stores the returned token
 */
async function login() {
    const username = document.getElementById('username').value;
    const password = document.getElementById('password').value;
    const output = document.getElementById('output');

    // Validate input - ensure both fields are filled
    if (!username || !password) {
        output.innerHTML = '<p style="color: red;">Error: Username and password are required</p>';
        return;
    }

    try {
        // Make POST request to login endpoint
        const response = await fetch(`${API_BASE}/login?api-version=1.0`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                username: username,
                password: password
            })
        });

        const data = await response.json();

        if (response.ok) {
            // Store the authentication token in local storage
            localStorage.setItem('authToken', data.token);
            output.innerHTML = `<p style="color: green;">Login successful! Token stored.</p>`;
            updateLoginStatus();

            // Clear password field for security
            document.getElementById('password').value = '';
        } else {
            // Display error message from server
            output.innerHTML = `<p style="color: red;">Login failed (Status ${response.status}): ${data.message || 'Unknown error'}</p>`;
        }
    } catch (error) {
        // Handle network or other errors
        output.innerHTML = `<p style="color: red;">Error: ${error.message}</p>`;
    }
}

/**
 * Retrieve a random GLaDOS quote from the server
 * Requires a valid authentication token
 */
async function getQuote() {
    const output = document.getElementById('output');
    const token = localStorage.getItem('authToken');

    // Check if user is logged in (has a token)
    if (!token) {
        output.innerHTML = '<p style="color: red;">Error: You must be logged in to get a quote. Please login first.</p>';
        return;
    }

    try {
        // Make GET request to quotes endpoint with Bearer token
        const response = await fetch(`${API_BASE}/glados?api-version=1.0`, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const data = await response.json();

        if (response.ok) {
            // Display the quote from GLaDOS
            output.innerHTML = `<p style="color: blue;"><strong>GLaDOS says:</strong> "${data.quote}"</p>`;
        } else {
            // Display error message
            output.innerHTML = `<p style="color: red;">Failed to get quote (Status ${response.status}): ${data.message || 'Unknown error'}</p>`;

            // If unauthorized, token might be expired or invalid
            if (response.status === 401) {
                output.innerHTML += '<p style="color: orange;">Your token may be expired. Please login again.</p>';
            }
        }
    } catch (error) {
        // Handle network or other errors
        output.innerHTML = `<p style="color: red;">Error: ${error.message}</p>`;
    }
}

/**
 * Log out the user by removing their authentication token
 * Clears the token from storage and resets the UI
 */
function logout() {
    const output = document.getElementById('output');

    // Remove authentication token from local storage
    localStorage.removeItem('authToken');

    output.innerHTML = '<p style="color: green;">Logged out successfully. Token removed from storage.</p>';
    updateLoginStatus();

    // Clear input fields
    document.getElementById('username').value = '';
    document.getElementById('password').value = '';
}