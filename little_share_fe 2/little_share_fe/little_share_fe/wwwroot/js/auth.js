// wwwroot/js/auth.js

async function logout() {
    try {
        const token = localStorage.getItem('token');
        
        if (token) {
            // Gọi API logout
            await fetch('https://localhost:5001/api/auth/logout', {
                method: 'POST',
                headers: {
                    'Authorization': 'Bearer ' + token,
                    'Content-Type': 'application/json'
                }
            });
        }
    } catch (error) {
        console.log('Logout error:', error);
    } finally {
        // Xóa token và session
        localStorage.removeItem('token');
        localStorage.removeItem('userId');
        localStorage.removeItem('userRole');
        localStorage.removeItem('userName');
        sessionStorage.clear();
        
        // Redirect về trang chủ
        window.location.href = '/';
    }
}

// Hàm kiểm tra đã đăng nhập chưa
function isLoggedIn() {
    return localStorage.getItem('token') !== null;
}

// Hàm lấy token
function getToken() {
    return localStorage.getItem('token');
}
