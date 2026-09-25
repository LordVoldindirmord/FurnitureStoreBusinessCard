(function () {
    function rebuildHiddenInputs(container, form, listName, idField, orderField) {
        form.querySelectorAll('input[data-sortable-input]').forEach(function (input) {
            input.remove();
        });

        var items = container.querySelectorAll('[data-sortable-id]');
        items.forEach(function (item, index) {
            var id = item.getAttribute('data-sortable-id');
            var order = index + 1;

            var idInput = document.createElement('input');
            idInput.type = 'hidden';
            idInput.name = listName + '[' + index + '].' + idField;
            idInput.value = id;
            idInput.setAttribute('data-sortable-input', 'true');
            form.appendChild(idInput);

            var orderInput = document.createElement('input');
            orderInput.type = 'hidden';
            orderInput.name = listName + '[' + index + '].' + orderField;
            orderInput.value = order;
            orderInput.setAttribute('data-sortable-input', 'true');
            form.appendChild(orderInput);
        });
    }

    function initSortable(container) {
        if (!window.Sortable) return;

        var formId = container.getAttribute('data-sortable-form');
        var form = document.getElementById(formId);
        if (!form) return;

        var listName = container.getAttribute('data-list-name');
        var idField = container.getAttribute('data-id-field');
        var orderField = container.getAttribute('data-order-field');

        new Sortable(container, {
            animation: 180,
            handle: '.drag-handle',
            ghostClass: 'sortable-ghost',
            chosenClass: 'sortable-chosen',
            onEnd: function () {
                rebuildHiddenInputs(container, form, listName, idField, orderField);
                form.submit();
            }
        });
    }

    document.addEventListener('DOMContentLoaded', function () {
        document.querySelectorAll('[data-sortable]').forEach(initSortable);
    });
})();
