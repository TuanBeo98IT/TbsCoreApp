var productController = function () {
    this.initialize = function () {
        loadCategories();
        loadData();
        registerEvents();
    }

    function registerEvents() {
        $('#ddlShowPage').on('change', function () {
            tbs.configs.pageSize = $(this).val();
            tbs.configs.pageIndex = 1;
            loadData(true);
        });
        $('#btnSearch').on('click', function () {
            loadData();
        });
        $('#txtKeyword').on('keypress', function (e) {
            if (e.which === 13) {
                loadData();
            }
        });
    }

    function loadCategories() {
        $.ajax({
            type: 'GET',
            url: '/Admin/Product/GetAllCategories',
            dataType: 'json',
            success: function (response) {
                var render = '<option value="">--Select category--</option>';
                $.each(response, function (i, item) {
                    render += '<option value="' + item.Id + '">' + item.Name + '</option>';
                });
                $('#ddlCategorySearch').html(render);
            },
            error: function (status) {
                console.log(status);
                tbs.notify('Cannot loading product category data', 'error');
            }
        });
    }

    function loadData(isPageChanged) {
        var template = $('#table-template').html();
        var render = "";

        $.ajax({
            type: 'GET',
            data: {
                categoryId: $('#ddlCategorySearch').val(),
                keyword: $('#txtKeyword').val(),
                page: tbs.configs.pageIndex,
                pageSize: tbs.configs.pageSize
            },
            url: '/admin/product/GetAllPaging',
            dataType: 'json',
            success: function (response) {
                $.each(response.Results, function (i, item) {
                    // ASP.NET Core mặc định trả về JSON dạng camelCase (chữ cái đầu viết thường)
                    render += Mustache.render(template, {
                        Id: item.Id,
                        Name: item.Name,
                        CategoryName: item.ProductCategory.Name,
                        Price: tbs.formatNumber(item.Price, 0),
                        Image: item.Image == null ? '<img src="/admin-side/dist/images/user.png" width=25' : '<img src="' + item.Image + '" width=25',
                        CreateDate: tbs.dateTimeFormatJson(item.DateCreated),
                        Status: tbs.getStatus(item.Status)
                    });
                });
                $('#lblTotalRecords').text(response.RowCount);
                // Đưa lệnh gán HTML ra ngoài vòng lặp $.each để tối ưu hiệu năng
                if (render !== '') {
                    $('#tbl-content').html(render);
                }
                // Gọi hàm phân trang
                wrapPaging(response.RowCount, function () {
                    loadData();
                }, isPageChanged);
            },
            error: function (status) {
                console.log(status);
                tbs.notify('Cannot load data', 'error');
            }
        });
    }

    function wrapPaging(recordCount, callBack, changePageSize) {
        var totalSize = Math.ceil(recordCount / tbs.configs.pageSize);
        //Unbind pagination if it existed or click change pagesize
        if ($('#paginationUL a').length === 0 || changePageSize === true) {
            $('#paginationUL').empty();
            $('#paginationUL').removeData("twbs-pagination");
            $('#paginationUL').unbind("page");
        }

        //Bind Pagination Event
        $('#paginationUL').twbsPagination({
            totalPages: totalSize,
            visiblePages: 7,
            first: 'First',
            prev: 'Prev',
            next: 'Next',
            last: 'Last',
            onPageClick: function (event, page) {
                tbs.configs.pageIndex = page;
                setTimeout(callBack(), 200);
            }
        });
    }
}