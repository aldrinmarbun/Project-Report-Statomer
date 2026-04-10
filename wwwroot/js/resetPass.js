// ## Important Variable to load at first
let user_data = null; // Contain all user data, including their roles and other info. Loaded at the start of the page.



// Reset User Password Section

document.getElementById('reset-password-form').addEventListener('submit', async function (e) {
    e.preventDefault(); // prevent full page reload

    // Get selected user
    const userDropdown = document.getElementById('userDropdown-reset-password');
    const selectedUser = userDropdown.value;

    // Get newPassword and confirmPassword
    const newPassword = document.getElementById('newPasswordInput').value;
    const confirmPassword = document.getElementById('confirmPasswordInput').value;

    // ✅ Client-side validation
    if (!selectedUser) {
        alert("Please select a user.");
        return;
    }

    if (!newPassword || !confirmPassword) {
        alert("Please enter both new password and confirm password.");
        return;
    }

    if (newPassword !== confirmPassword) {
        alert("Passwords do not match. Please re-enter.");
        return; // stop submission
    }

    // Identity password rules
    const hasUppercase = /[A-Z]/.test(newPassword);
    const hasLowercase = /[a-z]/.test(newPassword);
    const hasNonAlpha = /[^a-zA-Z0-9]/.test(newPassword);

    if (!hasUppercase) {
        alert("Password must have at least one uppercase letter.");
        return;
    }
    if (!hasLowercase) {
        alert("Password must have at least one lowercase letter.");
        return;
    }
    if (!hasNonAlpha) {
        alert("Password must have at least one non-alphanumeric character (e.g., !@#$%).");
        return;
    }

    let payload = {
        UserId: selectedUser,
        NewPassword: newPassword,
        ConfirmPassword: confirmPassword
    };

    try {
        // Replace with your actual API endpoint
        const response = await fetch(postResetUserPassword, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        if (!response.ok) throw new Error(`HTTP error! Status: ${response.status}`);

        const result = await response.json();
        // console.log("API Response:", result);
        alert("Password reset sucess updated successfully!");

        // ✅ Clear form after submit
        this.reset(); // resets user dropdown
        // rolesDropdown.innerHTML = '<option value="" disabled selected>Select roles</option>'; // clears roles

    } catch (error) {
        console.error("Failed to update password:", error);
        alert("Error updating roles. See console for details.");
    }

    //resetUserData();

});
// UTILS


// Wasteful to call API every time user switch tab,
// but this is the easiest way to ensure data is always up to date without complex state management.
// If performance becomes an issue,
// we can optimize later by caching data or only fetching necessary info for each tab.