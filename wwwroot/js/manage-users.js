

// ## Important Variable to load at first
let user_data = null; // Contain all user data, including their roles and other info. Loaded at the start of the page.


document.addEventListener("DOMContentLoaded", async function () {

    // # Do it once
    user_data = await callApi(postAllUserData, 'POST');
    loadUsersManageUserRoles(user_data);


    // Select all tabs
    document.querySelectorAll('#topMenu a[data-toggle="tab"]').forEach(tab => {
        tab.addEventListener('click', async function () {

            // Find the tab pane this tab points to
            const targetPaneId = tab.getAttribute('href'); // e.g. "#manage-user-roles"
            const pane = document.querySelector(targetPaneId);
            if (!pane) return;

            // Find a form inside this tab pane
            const form = pane.querySelector('form');
            if (form) {
                form.reset(); // reset all input/select values

                // Optional: reset any multi-selects manually
                const selects = form.querySelectorAll('select');
                selects.forEach(sel => {
                    sel.innerHTML = '<option value="" disabled selected>Select an option</option>';
                });
            }

            // console.log(`Form in ${targetPaneId} reset.`);


            // Fetch fresh user data for this tab
            let userData = [];
            try {
                userData = await callApi(postAllUserData, 'POST');
            } catch (error) {
                console.error("Failed to fetch users:", error);
                if (pane) pane.innerHTML += '<p class="text-danger">Failed to load users.</p>';
                return;
            }

            // Call loadUsers function for this tab
            switch (targetPaneId) {
                case "#manage-user-roles":
                    loadUsersManageUserRoles(userData); // pass pane if needed
                    break;

                case "#reset-user-password":
                    loadResetUserPassword(userData);
                    break;

                case "#delete-user":
                    loadDeleteUserAccount(userData);
                    break;
            }
        });
    });
});


document.querySelectorAll('#topMenu a[data-toggle="tab"]').forEach(tab => {
    tab.addEventListener('click', function (e) {

        // This is just for debugging, can remove later
        // but you know
        console.log("Tab opened:", e.target.id);
    });
});


// Manage User Roles
// Reload roles every time user changes
document.getElementById('userDropdown').addEventListener('change', function() {
    const selectedUser = this.value;
    loadRolesForUser(selectedUser);
});

async function loadUsersManageUserRoles(userData) {
    try {
        // Fetch users from your API
        const users = userData ;// await callApi(postAllUserData, 'POST');
        const dropdown = document.getElementById('userDropdown');

        // Reset dropdown options incase there is user changes on db
        dropdown.options.length = 0;
        dropdown.add(new Option("Select a user", ""));

        users.forEach(user => {
            const option = document.createElement('option');
            option.value = user.userId; // use UserName as the value
            option.textContent = `${user.userName} (${user.email})`; // display username and email
            dropdown.appendChild(option);
        });

    } catch (error) {
        console.error("Failed to load users:", error);
    }
}

async function loadRolesForUser(userId) {
    try {
        const rolesDropdown = document.getElementById('rolesDropdown');

        // Clear old roles
        rolesDropdown.innerHTML = '';

        if (!userId) return; // no user selected

        // Fetch user data by username (or filter from full list)
        const userRoles = await callApi(postCurrentUserRolesData, 'POST', { 'UserId': userId });
        const availableRoles = await callApi(getAllAvailableRoles, 'GET');

        if (!userRoles) return;

        // Create a Set of RoleIds the user already has for quick lookup
        const userRoleIds = new Set(userRoles.map(r => r.roleId));

        // Add all roles to dropdown
        availableRoles.forEach(role => {
            const option = document.createElement('option');
            option.value = role.roleId;
            option.textContent = role.roleName;

            // Pre-select if user already has this role
            if (userRoleIds.has(role.roleId)) {
                option.selected = true;
            }

            rolesDropdown.appendChild(option);
        });

    } catch (error) {
        console.error("Failed to load roles:", error);
    }
}

document.getElementById('manage-users-form').addEventListener('submit', async function(e) {
    e.preventDefault(); // prevent full page reload

    // Get selected user
    const userDropdown = document.getElementById('userDropdown');
    const selectedUser = userDropdown.value;

    // Get selected user
    const rolesDropdown = document.getElementById('rolesDropdown');
    const selectedRoles = Array.from(rolesDropdown.selectedOptions).map(o => o.value);


    // console.log("Selected UserId:", selectedUser);
    // console.log("Selected RolesID:", selectedRoles);


    let payload = {
        UserId: selectedUser,
        RoleIds: selectedRoles
    };

    try {
        // Replace with your actual API endpoint
        const response = await fetch(postUpdateUserRoles, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        if (!response.ok) throw new Error(`HTTP error! Status: ${response.status}`);

        const result = await response.json();
        // console.log("API Response:", result);
        alert("Roles updated successfully!");

        // ✅ Clear form after submit
        this.reset(); // resets user dropdown
        rolesDropdown.innerHTML = '<option value="" disabled selected>Select roles</option>'; // clears roles

    } catch (error) {
        console.error("Failed to update roles:", error);
        alert("Error updating roles. See console for details.");
    }

    resetUserData();
});


// Reset User Password Section

async function loadResetUserPassword(userData) {
    try {
        // Fetch users from your API
        const users = userData ;// await callApi(postAllUserData, 'POST');
        const dropdown = document.getElementById('userDropdown-reset-password');

        // Reset dropdown options incase there is user changes on db
        dropdown.options.length = 0;
        dropdown.add(new Option("Select a user", ""));

        users.forEach(user => {
            const option = document.createElement('option');
            option.value = user.userId; // use UserName as the value
            option.textContent = `${user.userName} (${user.email})`; // display username and email
            dropdown.appendChild(option);
        });

    } catch (error) {
        console.error("Failed to load users:", error);
    }
}

document.getElementById('reset-password-form').addEventListener('submit', async function(e) {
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

    resetUserData();

});

// Delete User Account Section
async function loadDeleteUserAccount(userData) {
    try {
        // Fetch users from your API
        const users = userData ;// await callApi(postAllUserData, 'POST');
        const dropdown = document.getElementById('userDropdown-delete-user');  

        // Reset dropdown options incase there is user changes on db
        dropdown.options.length = 0;
        dropdown.add(new Option("Select a user", ""));

        users.forEach(user => {
            const option = document.createElement('option');
            option.value = user.userId; // use UserName as the value
            option.textContent = `${user.userName} (${user.email})`; // display username and email
            dropdown.appendChild(option);
        });

    } catch (error) {
        console.error("Failed to load users:", error);
    }
}

document.getElementById('delete-user-form').addEventListener('submit', async function(e) {
    e.preventDefault(); // prevent full page reload


    // Get selected user
    const userDropdown = document.getElementById('userDropdown-delete-user');
    const selectedUser = userDropdown.value;


    const adminPassword = document.getElementById('adminPasswordInput').value;


    let payload = {
        UserId: selectedUser,
        AdminPassword: adminPassword
    };

    try {
        // Replace with your actual API endpoint
        const response = await fetch(postDeleteUser, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        if (!response.ok) throw new Error(`HTTP error! Status: ${response.status}`);

        const result = await response.json();
        // console.log("API Response:", result);
        alert("User have been deleted");

        // ✅ Clear form after submit
        this.reset(); // resets user dropdown
        // rolesDropdown.innerHTML = '<option value="" disabled selected>Select roles</option>'; // clears roles

    } catch (error) {
        console.error("Failed to update password:", error);
        alert("Error Deleting User. See console for details.");
    }
    
    resetUserData();
});


// UTILS
async function callApi(url, method, body = null) {
    try {
        const options = {
            method: method,
            headers: {
                "Content-Type": "application/json"
            }
        };

        if (body && method !== "GET") {
            options.body = JSON.stringify(body);
        }

        const response = await fetch(url, options);

        if (!response.ok) {
            throw new Error(`HTTP error! Status: ${response.status}`);
        }

        const data = await response.json();
        // console.log("Response:", data);

        return data;

    } catch (error) {
        console.error("API Error:", error);
    }
}


// Wasteful to call API every time user switch tab, 
// but this is the easiest way to ensure data is always up to date without complex state management. 
// If performance becomes an issue, 
// we can optimize later by caching data or only fetching necessary info for each tab.
async function resetUserData()  {
    // Reload user data and refresh all tabs


    // console.log("Resetting user data and refreshing tabs...");
    // console.log("Old user data:", user_data);
    user_data = null; // clear old data first
    user_data = await callApi(postAllUserData, 'POST');

    // console.log("New user data:", user_data);
    loadUsersManageUserRoles(user_data);
    loadResetUserPassword(user_data);
    loadDeleteUserAccount(user_data);
}