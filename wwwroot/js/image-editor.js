// Image Editor - MIND2DECK Phase 2
// Basic canvas editing for generated images (brightness, contrast, crop, filters)

class ImageEditor {
    constructor(containerId) {
        this.container = document.getElementById(containerId);
        this.canvas = null;
        this.ctx = null;
        this.originalImageData = null;
        this.currentImageData = null;
        this.isEditing = false;
        
        this.init();
    }

    init() {
        this.canvas = document.createElement('canvas');
        this.ctx = this.canvas.getContext('2d');
        this.container.appendChild(this.canvas);
        
        // Controls
        this.createControls();
        this.attachEventListeners();
    }

    createControls() {
        const controls = `
            <div class="controls">
                <h4>Image Editor</h4>
                <div>
                    <label>Brightness: <input type="range" id="brightness" min="-100" max="100" value="0"></label>
                    <label>Contrast: <input type="range" id="contrast" min="-100" max="100" value="0"></label>
                    <label>Saturation: <input type="range" id="saturation" min="-100" max="100" value="0"></label>
                </div>
                <div>
                    <button id="grayscale">Grayscale</button>
                    <button id="sepia">Sepia</button>
                    <button id="invert">Invert</button>
                    <button id="reset">Reset</button>
                </div>
                <div>
                    <label>Crop:
                        <input type="range" id="cropX" min="0" max="100" value="0">
                        <input type="range" id="cropY" min="0" max="100" value="0">
                        <input type="range" id="cropW" min="10" max="100" value="100">
                    </label>
                </div>
                <button id="download">Download Edited Image</button>
            </div>
        `;
        this.container.insertAdjacentHTML('beforeend', controls);
    }

    loadImage(imageUrl) {
        const img = new Image();
        img.crossOrigin = 'anonymous';
        img.onload = () => {
            this.canvas.width = img.width;
            this.canvas.height = img.height;
            this.ctx.drawImage(img, 0, 0);
            this.originalImageData = this.ctx.getImageData(0, 0, img.width, img.height);
            this.currentImageData = this.originalImageData;
            this.updateCanvas();
        };
        img.src = imageUrl;
    }

    attachEventListeners() {
        const sliders = ['brightness', 'contrast', 'saturation', 'cropX', 'cropY', 'cropW'];
        sliders.forEach(id => {
            document.getElementById(id).addEventListener('input', () => this.applyFilters());
        });

        document.getElementById('grayscale').onclick = () => this.applyFilter('grayscale');
        document.getElementById('sepia').onclick = () => this.applyFilter('sepia');
        document.getElementById('invert').onclick = () => this.applyFilter('invert');
        document.getElementById('reset').onclick = () => this.reset();
        document.getElementById('download').onclick = () => this.download();
    }

    applyFilters() {
        if (!this.originalImageData) return;

        const brightness = parseInt(document.getElementById('brightness').value);
        const contrast = parseInt(document.getElementById('contrast').value);
        const saturation = parseInt(document.getElementById('saturation').value);
        const cropX = parseInt(document.getElementById('cropX').value) / 100;
        const cropY = parseInt(document.getElementById('cropY').value) / 100;
        const cropW = parseInt(document.getElementById('cropW').value) / 100;

        let imageData = this.originalImageData;
        
        // Crop first
        const sourceX = imageData.width * cropX * 0.8;
        const sourceY = imageData.height * cropY * 0.8;
        const sourceW = imageData.width * cropW * 0.8;
        imageData = this.cropImageData(imageData, sourceX, sourceY, sourceW, sourceW * (imageData.height / imageData.width));
        
        // Apply brightness/contrast/saturation
        imageData = this.adjustBrightness(imageData, brightness);
        imageData = this.adjustContrast(imageData, contrast);
        imageData = this.adjustSaturation(imageData, saturation);
        
        this.currentImageData = imageData;
        this.updateCanvas();
    }

    applyFilter(type) {
        if (!this.originalImageData) return;
        
        let imageData = this.originalImageData;
        switch(type) {
            case 'grayscale':
                imageData = this.grayscale(imageData);
                break;
            case 'sepia':
                imageData = this.sepia(imageData);
                break;
            case 'invert':
                imageData = this.invert(imageData);
                break;
        }
        this.currentImageData = imageData;
        this.updateCanvas();
    }

    cropImageData(imageData, x, y, w, h) {
        const tempCanvas = document.createElement('canvas');
        const tempCtx = tempCanvas.getContext('2d');
        tempCanvas.width = imageData.width;
        tempCanvas.height = imageData.height;
        tempCtx.putImageData(imageData, 0, 0);
        const cropped = tempCtx.getImageData(x, y, w, h);
        return cropped;
    }

    adjustBrightness(imageData, value) {
        const data = imageData.data;
        for (let i = 0; i < data.length; i += 4) {
            data[i] = Math.min(255, Math.max(0, data[i] + value * 2.55));
            data[i+1] = Math.min(255, Math.max(0, data[i+1] + value * 2.55));
            data[i+2] = Math.min(255, Math.max(0, data[i+2] + value * 2.55));
        }
        return imageData;
    }

    adjustContrast(imageData, value) {
        const factor = (259 * (value + 255)) / (255 * (259 - value));
        const data = imageData.data;
        for (let i = 0; i < data.length; i += 4) {
            data[i] = factor * (data[i] - 128) + 128;
            data[i+1] = factor * (data[i+1] - 128) + 128;
            data[i+2] = factor * (data[i+2] - 128) + 128;
        }
        return imageData;
    }

    adjustSaturation(imageData, value) {
        const data = imageData.data;
        const lumR = 0.3086;
        const lumG = 0.6094;
        const lumB = 0.0820;
        
        for (let i = 0; i < data.length; i += 4) {
            let r = data[i], g = data[i+1], b = data[i+2];
            let l = lumR * r + lumG * g + lumB * b;
            r = l + value * 0.01 * (r - l);
            g = l + value * 0.01 * (g - l);
            b = l + value * 0.01 * (b - l);
            
            data[i] = Math.min(255, Math.max(0, r));
            data[i+1] = Math.min(255, Math.max(0, g));
            data[i+2] = Math.min(255, Math.max(0, b));
        }
        return imageData;
    }

    grayscale(imageData) {
        const data = imageData.data;
        for (let i = 0; i < data.length; i += 4) {
            const avg = 0.3 * data[i] + 0.59 * data[i+1] + 0.11 * data[i+2];
            data[i] = data[i+1] = data[i+2] = avg;
        }
        return imageData;
    }

    sepia(imageData) {
        const data = imageData.data;
        for (let i = 0; i < data.length; i += 4) {
            const r = data[i], g = data[i+1], b = data[i+2];
            data[i] = Math.min(255, 0.393*r + 0.769*g + 0.189*b);
            data[i+1] = Math.min(255, 0.349*r + 0.686*g + 0.168*b);
            data[i+2] = Math.min(255, 0.272*r + 0.534*g + 0.131*b);
        }
        return imageData;
    }

    invert(imageData) {
        const data = imageData.data;
        for (let i = 0; i < data.length; i += 4) {
            data[i] = 255 - data[i];
            data[i+1] = 255 - data[i+1];
            data[i+2] = 255 - data[i+2];
        }
        return imageData;
    }

    reset() {
        if (this.originalImageData) {
            this.currentImageData = this.originalImageData;
            this.updateCanvas();
            // Reset sliders
            document.getElementById('brightness').value = 0;
            document.getElementById('contrast').value = 0;
            document.getElementById('saturation').value = 0;
            document.getElementById('cropX').value = 0;
            document.getElementById('cropY').value = 0;
            document.getElementById('cropW').value = 100;
        }
    }

    updateCanvas() {
        if (this.currentImageData) {
            this.canvas.width = this.currentImageData.width;
            this.canvas.height = this.currentImageData.height;
            this.ctx.putImageData(this.currentImageData, 0, 0);
        }
    }

    download() {
        const link = document.createElement('a');
        link.download = 'edited-image.png';
        link.href = this.canvas.toDataURL();
        link.click();
    }
}

// Initialize editors for image gallery
document.addEventListener('DOMContentLoaded', () => {
    const editButtons = document.querySelectorAll('.edit-image');
    editButtons.forEach(btn => {
        btn.addEventListener('click', (e) => {
            const imgUrl = e.target.dataset.imageUrl;
            const editorContainer = document.getElementById('image-editor-container') || document.createElement('div');
            editorContainer.id = 'image-editor-container';
            document.body.appendChild(editorContainer);
            new ImageEditor('image-editor-container');
            editorContainer.querySelector('.ImageEditor').loadImage(imgUrl);
        });
    });
});

