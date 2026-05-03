window.addEventListener("DOMContentLoaded", function () {

    const container = document.getElementById("movieList");

    if (!container) {
        console.log("❌ Không tìm thấy movieList");
        return;
    }

    console.log("🔥 movie.js chạy OK");

    fetch("https://localhost:7106/api/Phim")
        .then(res => res.json())
        .then(data => {

            console.log("DATA PHIM:", data);

            let html = "";

            data.forEach(p => {

                html += `
                <div class="col-md-3 col-sm-6 mb-4">
                    <div class="card h-100">

                        <img src="${p.hinhAnh ? p.hinhAnh : '/assets/img/no-image.png'}"
                             class="card-img-top">

                        <div class="card-body">
                            <h5 class="card-title">${p.tenPhim ?? 'Không có tên'}</h5>
                        </div>

                    </div>
                </div>`;
            });

            container.innerHTML = html;
        })
        .catch(err => {
            console.log("❌ Lỗi load phim:", err);
        });
});