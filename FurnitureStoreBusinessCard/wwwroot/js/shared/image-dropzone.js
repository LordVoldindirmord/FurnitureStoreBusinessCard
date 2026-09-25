(function () {
    function isImageFile(file) {
        return file && file.type && file.type.startsWith('image/');
    }

    function collectImageFiles(fileList) {
        var files = [];
        for (var i = 0; i < fileList.length; i++) {
            if (isImageFile(fileList[i])) {
                files.push(fileList[i]);
            }
        }
        return files;
    }

    function setFileInputFiles(fileInput, files) {
        var dataTransfer = new DataTransfer();
        files.forEach(function (file) {
            dataTransfer.items.add(file);
        });
        fileInput.files = dataTransfer.files;
    }

    function updateDropzoneState(dropzone, files) {
        var fileList = dropzone.querySelector('[data-dropzone-filelist]');
        if (!fileList) return;

        fileList.innerHTML = '';

        if (files.length === 0) {
            fileList.hidden = true;
            dropzone.classList.remove('image-dropzone--filled');
            return;
        }

        files.forEach(function (file) {
            var item = document.createElement('li');
            item.textContent = file.name;
            fileList.appendChild(item);
        });

        fileList.hidden = false;
        dropzone.classList.add('image-dropzone--filled');
    }

    function initMultiDropzone(dropzone) {
        var fileInput = dropzone.querySelector('input[type="file"]');
        if (!fileInput) return;

        var browseBtn = dropzone.querySelector('[data-dropzone-browse]');

        function applyFiles(files) {
            setFileInputFiles(fileInput, files);
            updateDropzoneState(dropzone, files);
        }

        function mergeWithExisting(incoming) {
            var existing = collectImageFiles(fileInput.files);
            return existing.concat(incoming);
        }

        if (browseBtn) {
            browseBtn.addEventListener('click', function (event) {
                event.preventDefault();
                event.stopPropagation();
                fileInput.click();
            });
        }

        dropzone.addEventListener('click', function (event) {
            if (event.target.closest('[data-dropzone-browse]')) return;
            fileInput.click();
        });

        dropzone.addEventListener('dragover', function (event) {
            event.preventDefault();
            dropzone.classList.add('image-dropzone--dragover');
        });

        dropzone.addEventListener('dragleave', function () {
            dropzone.classList.remove('image-dropzone--dragover');
        });

        dropzone.addEventListener('drop', function (event) {
            event.preventDefault();
            dropzone.classList.remove('image-dropzone--dragover');

            var dropped = collectImageFiles(event.dataTransfer.files);
            if (dropped.length === 0) {
                alert('Можно загружать только изображения.');
                return;
            }

            applyFiles(mergeWithExisting(dropped));
        });

        fileInput.addEventListener('change', function () {
            var files = collectImageFiles(fileInput.files);

            if (fileInput.files.length > 0 && files.length === 0) {
                alert('Можно загружать только изображения.');
                applyFiles([]);
                return;
            }

            applyFiles(files);
        });
    }

    document.addEventListener('DOMContentLoaded', function () {
        document.querySelectorAll('[data-image-dropzone][data-dropzone-multiple]').forEach(initMultiDropzone);
    });
})();
