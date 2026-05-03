document.addEventListener("DOMContentLoaded", function () {

    // LOAD HEADER
    fetch("partials/header.html")
        .then(r => r.text())
        .then(html => {
            document.getElementById("header").innerHTML = html;
            setTimeout(initAuth, 0);
        });

    // LOAD FOOTER
    fetch("partials/footer.html")
        .then(r => r.text())
        .then(html => {
            document.getElementById("footer").innerHTML = html;
        });
});

function initAuth() {

    const authArea = document.getElementById("authArea");
    if (!authArea) return;

    const user = JSON.parse(localStorage.getItem("user"));

    if (user) {
        authArea.innerHTML = `
            <li>
                <span style="color:white;">👋 ${user.tenDangNhap}</span>
                <a href="#" id="logoutBtn" style="color:red;">Logout</a>
            </li>
        `;

        document.getElementById("logoutBtn").addEventListener("click", function () {
            localStorage.removeItem("user");
            location.reload();
        });

    } else {
        authArea.innerHTML = `
            <li><a href="login.html">Login</a></li>
            <li><a href="register.html">Register</a></li>
        `;
    }
}