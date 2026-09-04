var productCategoryController = function () {
    this.initialize = function () {
        loadData();
    }

    function loadData() {
        $.ajax({
            type: 'GET',
            url: '/Admin/ProductCategory/GetAll',
            dataType: 'json',
            success: function (response) {
                var data = [];
                $.each(response, function (i, item) {
                    data.push({
                        id: item.Id,
                        text: item.Name,
                        parentId: item.ParentId,
                        sortOrder: item.SortOrder
                    });
                });
                var treeArr = tbs.unflattern(data);
                treeArr.sort(function (a, b) {
                    return a.sortOrder - b.sortOrder;
                });
                //var $tree = $('#treeProductCategory');
                $('#treeProductCategory').tree({
                    data: treeArr,
                    dnd: true,
                    onDrop: function (target, source, point) {
                        var $tree = $(this);
                        var targetNode = $tree.tree('getNode', target);

                        // 1. Trường hợp kéo làm con (append)
                        if (point === 'append') {
                            var children = targetNode.children || [];

                            // Xây dựng object dạng Key-Value chuẩn cho C# Dictionary
                            var postData = {
                                sourceId: source.id,
                                targetId: targetNode.id
                            };

                            // Bind thứ tự SortOrder cho các node con
                            $.each(children, function (i, item) {
                                postData['items[' + item.id + ']'] = i;
                            });
                            // Thêm chính source node vào danh sách con với thứ tự cuối cùng
                            postData['items[' + source.id + ']'] = children.length;

                            $.ajax({
                                url: '/Admin/ProductCategory/UpdateParentId',
                                type: 'POST',
                                data: postData,
                                success: function () {
                                    tbs.notify('Updated successfully', 'success');
                                    loadData();
                                },
                                error: function () {
                                    tbs.notify('Update failed', 'error');
                                    loadData();
                                }
                            });
                        }
                        // 2. Trường hợp kéo nằm trên (top) hoặc dưới (bottom) một node khác
                        else if (point === 'top' || point === 'bottom') {
                            // Lấy cha của targetNode (nếu targetNode là Root thì parentNode = null)
                            var parentNode = $tree.tree('getParent', target);
                            var parentId = parentNode ? parentNode.id : 0;

                            // Lấy toàn bộ anh em cùng cấp với targetNode
                            var siblings = parentNode ? parentNode.children : $tree.tree('getRoots');

                            var postData = {
                                sourceId: source.id,
                                targetId: parentId
                            };

                            // Tính toán và gán lại SortOrder cho toàn bộ node cùng cấp
                            var sortIndex = 0;
                            $.each(siblings, function (i, item) {
                                if (item.id !== source.id) {
                                    postData['items[' + item.id + ']'] = sortIndex++;
                                }
                            });
                            postData['items[' + source.id + ']'] = sortIndex;

                            $.ajax({
                                url: '/Admin/ProductCategory/UpdateParentId',
                                type: 'POST',
                                data: postData,
                                success: function () {
                                    tbs.notify('Reordered successfully', 'success');
                                    loadData();
                                },
                                error: function () {
                                    tbs.notify('Update failed', 'error');
                                    loadData();
                                }
                            });
                        }
                    }
                });
            },
            error: function (status) {
                console.log(status);
                tbs.notify('Cannot load data', 'error');
            }
        });
    }
}