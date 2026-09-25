(function () {
    var cropper = null;
    var modal = document.getElementById('image-crop-modal');
    var sourceImage = document.getElementById('crop-source-image');
    var confirmBtn = document.getElementById('crop-confirm-btn');
    var croppedField = null;
    var preview = null;
    var currentObjectUrl = null;

    function destroyCropper() {
        if (cropper) {
            cropper.destroy();
            cropper = null;
        }
    }

    function revokeObjectUrl() {
        if (currentObjectUrl) {
            URL.revokeObjectURL(currentObjectUrl);
            currentObjectUrl = null;
        }
    }

    function closeModal() {
        destroyCropper();
        revokeObjectUrl();
        sourceImage.removeAttribute('src');
        if (modal) modal.hidden = true;
    }

    function isImageFile(file) {
        return file && file.type && file.type.startsWith('image/');
    }

    function setFileInput(fileInput, file) {
        var dataTransfer = new DataTransfer();
        dataTransfer.items.add(file);
        fileInput.files = dataTransfer.files;
    }

    function updateDropzoneState(dropzone, file) {
        var filename = dropzone.querySelector('[data-dropzone-filename]');
        if (!filename) return;

        if (file) {
            filename.textContent = file.name;
            filename.hidden = false;
            dropzone.classList.add('image-dropzone--filled');
        } else {
            filename.textContent = '';
            filename.hidden = true;
            dropzone.classList.remove('image-dropzone--filled');
        }
    }

    function openModal(file, field, previewElement) {
        if (!modal || !sourceImage || !window.Cropper) return;

        croppedField = field;
        preview = previewElement;

        revokeObjectUrl();
        currentObjectUrl = URL.createObjectURL(file);

        modal.hidden = false;
        sourceImage.src = currentObjectUrl;

        sourceImage.onload = function () {
            destroyCropper();
            cropper = new Cropper(sourceImage, {
                aspectRatio: 4 / 3,
                viewMode: 1,
                autoCropArea: 1,
                responsive: true,
                background: false
            });
        };
    }

    function confirmCrop() {
        if (!cropper || !croppedField) return;

        var canvas = cropper.getCroppedCanvas({
            width: 1200,
            height: 900,
            imageSmoothingEnabled: true,
            imageSmoothingQuality: 'high'
        });

        if (!canvas) return;

        var dataUrl = canvas.toDataURL('image/jpeg', 0.92);
        croppedField.value = dataUrl;

        if (preview) {
            preview.src = dataUrl;
            preview.hidden = false;
        }

        closeModal();
    }

    function processSelectedFile(file, fileInput, field, previewElement, dropzone) {
        if (!isImageFile(file)) {
            alert('Можно загружать только изображения.');
            return;
        }

        setFileInput(fileInput, file);
        updateDropzoneState(dropzone, file);
        openModal(file, field, previewElement);
    }

    function initDropzone(dropzone, fileInput, field, previewElement) {
        var browseBtn = dropzone.querySelector('[data-dropzone-browse]');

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

            var file = event.dataTransfer.files && event.dataTransfer.files[0];
            if (!file) return;

            processSelectedFile(file, fileInput, field, previewElement, dropzone);
        });
    }

    function initImageCropper(form) {
        var fileInput = form.querySelector('[data-crop-source]');
        var field = form.querySelector('[data-crop-result]');
        var previewElement = form.querySelector('[data-crop-preview]');
        var dropzone = form.querySelector('[data-image-dropzone]');
        var isOptional = form.getAttribute('data-crop-optional') === 'true';

        if (!fileInput || !field) return;

        if (dropzone) {
            initDropzone(dropzone, fileInput, field, previewElement);
        }

        fileInput.addEventListener('change', function () {
            var file = fileInput.files && fileInput.files[0];
            if (!file) {
                field.value = '';
                if (previewElement) previewElement.hidden = true;
                if (dropzone) updateDropzoneState(dropzone, null);
                return;
            }

            processSelectedFile(file, fileInput, field, previewElement, dropzone);
        });

        form.addEventListener('submit', function (event) {
            var hasFile = fileInput.files && fileInput.files.length > 0;
            if ((isOptional && !hasFile) || (!isOptional && field.value)) {
                return;
            }

            if (!isOptional && hasFile && !field.value) {
                event.preventDefault();
                alert('Обрежьте изображение для карточки на главной странице.');
                return;
            }

            if (!isOptional && !field.value) {
                event.preventDefault();
                alert('Выберите изображение и выполните обрезку.');
            }
        });
    }

    document.addEventListener('DOMContentLoaded', function () {
        if (confirmBtn) confirmBtn.addEventListener('click', confirmCrop);

        document.querySelectorAll('[data-crop-close]').forEach(function (button) {
            button.addEventListener('click', closeModal);
        });

        document.querySelectorAll('[data-image-crop-form]').forEach(initImageCropper);
    });
})();
