

// ## Important Variable to load at first
let user_data = null; // Contain all user data, including their roles and other info. Loaded at the start of the page.


document.addEventListener("DOMContentLoaded", function () {
    loadUsers();
    
    // user_data = callApi(postAllUserData, 'POST');
});


// Manage User Roles

// Reload roles every time user changes
document.getElementById('userDropdown').addEventListener('change', function() {
    const selectedUser = this.value;
    loadRolesForUser(selectedUser);
});

async function loadUsers() {
    try {
        // Fetch users from your API
        const users = await  callApi(postAllUserData, 'POST');;

        const dropdown = document.getElementById('userDropdown');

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


    console.log("Selected UserId:", selectedUser);
    console.log("Selected RolesID:", selectedRoles);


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
        console.log("API Response:", result);
        alert("Roles updated successfully!");

        // ✅ Clear form after submit
        this.reset(); // resets user dropdown
        rolesDropdown.innerHTML = '<option value="" disabled selected>Select roles</option>'; // clears roles

    } catch (error) {
        console.error("Failed to update roles:", error);
        alert("Error updating roles. See console for details.");
    }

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
        console.log("Response:", data);

        return data;

    } catch (error) {
        console.error("API Error:", error);
    }
}