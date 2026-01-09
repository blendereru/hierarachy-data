$(document).ready(function() {
    console.log('Hierarchy page loaded');
    
    let currentEditingId = null;
    let currentParentId = null;
    
    function loadParentOptions(excludeId = null) {
        $.ajax({
            url: '/Hierarchy/GetAllForSelect',
            method: 'GET',
            success: function(data) {
                const select = $('#nodeParent');
                select.empty();
                select.append('<option value="">-- Корневой элемент --</option>');

                data.forEach(function(item) {
                    if (item.id !== excludeId) {
                        select.append(`<option value="${item.id}">${item.name}</option>`);
                    }
                });
            },
            error: function() {
                console.error('Ошибка загрузки списка элементов');
            }
        });
    }
    
    $('#addRootNode').on('click', function() {
        openModal('add', null, null);
    });
    
    $(document).on('click', '.add-action', function(e) {
        e.stopPropagation();
        const parentId = $(this).data('id');
        openModal('add', null, parentId);
    });
    
    $(document).on('click', '.edit-action', function(e) {
        e.stopPropagation();
        const nodeId = $(this).data('id');
        const nodeName = $(this).data('name');
        const parentId = $(this).data('parent');
        openModal('edit', nodeId, parentId, nodeName);
    });
    
    function openModal(mode, nodeId, parentId, nodeName = '') {
        if (mode === 'add') {
            $('#modalTitle').text(parentId ? 'Добавить дочерний элемент' : 'Добавить корневой элемент');
            $('#nodeId').val('');
            $('#nodeName').val('');
            currentEditingId = null;
            currentParentId = parentId || null;

            loadParentOptions();
            if (parentId) {
                setTimeout(() => $('#nodeParent').val(parentId), 100);
            }
        } else if (mode === 'edit') {
            $('#modalTitle').text('Редактировать элемент');
            $('#nodeId').val(nodeId);
            $('#nodeName').val(nodeName);
            currentEditingId = nodeId;
            currentParentId = parentId;

            loadParentOptions(nodeId);
            if (parentId) {
                setTimeout(() => $('#nodeParent').val(parentId), 100);
            }
        }

        $('#nodeModal').addClass('show');
        $('#nodeName').focus();
    }
    
    function closeModal() {
        $('#nodeModal').removeClass('show');
        $('#nodeName').val('');
        $('#nodeParent').val('');
        currentEditingId = null;
        currentParentId = null;
    }

    $('.close, #cancelNode').on('click', closeModal);
    
    $('#nodeModal').on('click', function(e) {
        if (e.target === this) {
            closeModal();
        }
    });
    
    $('#saveNode').on('click', function() {
        const nodeName = $('#nodeName').val().trim();
        const parentId = $('#nodeParent').val() || null;

        if (!nodeName) {
            alert('Пожалуйста, введите наименование элемента');
            return;
        }

        if (currentEditingId) {
            // Редактирование
            $.ajax({
                url: '/Hierarchy/Edit',
                method: 'POST',
                data: {
                    Id: currentEditingId,
                    Name: nodeName,
                    ParentId: parentId
                },
                success: function(response) {
                    console.log('Элемент обновлен');
                    closeModal();
                    location.reload();
                },
                error: function(xhr) {
                    alert('Ошибка при сохранении: ' + (xhr.responseText || 'Неизвестная ошибка'));
                }
            });
        } else {
            $.ajax({
                url: '/Hierarchy/Create',
                method: 'POST',
                data: {
                    Name: nodeName,
                    ParentId: parentId
                },
                success: function(response) {
                    console.log('Элемент создан');
                    closeModal();
                    location.reload();
                },
                error: function(xhr) {
                    alert('Ошибка при создании: ' + (xhr.responseText || 'Неизвестная ошибка'));
                }
            });
        }
    });
    
    $(document).on('click', '.delete-action', function(e) {
        e.stopPropagation();
        const nodeId = $(this).data('id');

        if (confirm('Вы уверены, что хотите удалить этот элемент и все его дочерние элементы?')) {
            $.ajax({
                url: '/Hierarchy/Delete',
                method: 'POST',
                data: { Id: nodeId },
                success: function(response) {
                    console.log('Элемент удален');
                    location.reload();
                },
                error: function(xhr) {
                    alert('Ошибка при удалении: ' + (xhr.responseText || 'Неизвестная ошибка'));
                }
            });
        }
    });

    $(document).on('click', '.toggle', function(e) {
        e.stopPropagation();
        const toggle = $(this);
        const li = toggle.closest('.tree-node');
        const children = li.find('> .children');

        if (!children.length) return;

        const isLoaded = children.attr('data-loaded') === 'true';

        if (!isLoaded) {
            const nodeId = li.data('id');

            $.ajax({
                url: '/Hierarchy/GetChildren',
                method: 'GET',
                data: { parentId: nodeId },
                success: function(html) {
                    children.html(html);
                    children.attr('data-loaded', 'true');
                    children.addClass('visible');
                    toggle.text('−');
                },
                error: function() {
                    alert('Ошибка при загрузке дочерних элементов');
                }
            });
        } else {
            children.toggleClass('visible');
            toggle.text(children.hasClass('visible') ? '−' : '+');
        }
    });
    
    $('#nodeName').on('keypress', function(e) {
        if (e.which === 13) {
            $('#saveNode').click();
        }
    });
});