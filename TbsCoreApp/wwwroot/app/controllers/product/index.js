var productController = function () {
    this.initialize = function () {
        loadData();
    }

    function registerEvents() {
    }

    function loadData() {
        var template = $('#table-template').html();
        var render = "";

        $.ajax({
            type: 'GET',
            url: '/admin/product/GetAll',
            dataType: 'json',
            success: function (response) {
                $.each(response, function (i, item) {
                    // ASP.NET Core mặc định trả về JSON dạng camelCase (chữ cái đầu viết thường)
                    render += Mustache.render(template, {
                        Id: item.Id,
                        Name: item.Name,
                        CategoryName: item.ProductCategory.Name,
                        Price: tbs.formatNumber(item.Price,0),
                        Image: item.Image == null ? '<img src="/admin-side/dist/images/user.png" width=25' : '<img src="' + item.Image + '" width=25',
                        CreateDate: tbs.dateTimeFormatJson(item.DateCreated),
                        Status: tbs.getStatus(item.Status)
                    });
                });

                // Đưa lệnh gán HTML ra ngoài vòng lặp $.each để tối ưu hiệu năng
                if (render !== '') {
                    $('#tbl-content').html(render);
                }
            },
            error: function (status) {
                console.log(status);
                tbs.notify('Cannot load data', 'error');
            }
        });
    }
}