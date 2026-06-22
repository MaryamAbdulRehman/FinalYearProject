/**
 * Image Download Manager
 * Handles image download functionality with multiple format support
 */

class ImageDownloadManager {
    constructor() {
        this.generatedImages = [];
        this.currentFormat = 'png';
        this.currentQuality = 90;
        this.currentResolution = '1024x1024';
        this.selectedImages = new Set();
        this.initializeElements();
        this.attachEventListeners();
    }

    /**
     * Initialize DOM elements
     */
    initializeElements() {
        this.downloadFormatSelect = document.getElementById('downloadFormat');
        this.downloadAllBtn = document.getElementById('downloadAllBtn');
        this.downloadSelectedBtn = document.getElementById('downloadSelectedBtn');
        this.downloadZipBtn = document.getElementById('downloadZipBtn');
        this.qualitySlider = document.getElementById('qualitySlider');
        this.qualityValue = document.getElementById('qualityValue');
        this.resolutionSelect = document.getElementById('resolution');
        this.formatButtons = document.querySelectorAll('.format-btn');
    }

    /**
     * Attach event listeners to DOM elements
     */
    attachEventListeners() {
        if (this.downloadAllBtn) {
            this.downloadAllBtn.addEventListener('click', () => this.downloadAllImages());
        }

        if (this.downloadSelectedBtn) {
            this.downloadSelectedBtn.addEventListener('click', () => this.downloadSelectedImages());
        }

        if (this.downloadZipBtn) {
            this.downloadZipBtn.addEventListener('click', () => this.downloadAsZip());
        }

        if (this.qualitySlider) {
            this.qualitySlider.addEventListener('input', (e) => {
                this.currentQuality = parseInt(e.target.value);
                if (this.qualityValue) {
                    this.qualityValue.textContent = this.currentQuality + '%';
                }
            });
        }

        if (this.resolutionSelect) {
            this.resolutionSelect.addEventListener('change', (e) => {
                this.currentResolution = e.target.value;
            });
        }

        this.formatButtons.forEach(btn => {
            btn.addEventListener('click', (e) => {
                this.formatButtons.forEach(b => b.classList.remove('active'));
                e.target.classList.add('active');
                this.currentFormat = e.target.dataset.format;
                if (this.downloadFormatSelect) {
                    this.downloadFormatSelect.value = this.currentFormat;
                }
            });
        });
    }

    /**
     * Add image to download manager
     */
    addImage(imageData) {
        this.generatedImages.push({
            ...imageData,
            selected: false
        });
    }

    /**
     * Clear all images
     */
    clearImages() {
        this.generatedImages = [];
        this.selectedImages.clear();
    }

    /**
     * Toggle image selection
     */
    toggleImageSelection(imageId) {
        if (this.selectedImages.has(imageId)) {
            this.selectedImages.delete(imageId);
        } else {
            this.selectedImages.add(imageId);
        }

        // Update UI
        const image = this.generatedImages.find(img => img.id === imageId);
        if (image) {
            image.selected = !image.selected;
        }

        this.updateImageCardUI(imageId);
    }

    /**
     * Update image card UI
     */
    updateImageCardUI(imageId) {
        const card = document.querySelector(`[data-id="${imageId}"]`);
        if (!card) return;

        const image = this.generatedImages.find(img => img.id === imageId);
        const btn = card.querySelector('.select i');

        if (image.selected) {
            card.classList.add('selected');
            if (btn) {
                btn.className = 'fas fa-check-square';
                btn.style.color = '#9D4EDD';
            }
        } else {
            card.classList.remove('selected');
            if (btn) {
                btn.className = 'far fa-square';
                btn.style.color = '';
            }
        }
    }

    /**
     * Download single image with selected settings
     */
    async downloadSingleImage(imageId) {
        const image = this.generatedImages.find(img => img.id === imageId);
        if (!image) {
            this.showNotification('Image not found', 'error');
            return;
        }

        try {
            const canvas = await this.createCanvasFromImage(image.url);
            if (!canvas) return;

            const link = document.createElement('a');
            const fileName = this.generateFileName(this.currentFormat);

            switch (this.currentFormat) {
                case 'png':
                    link.href = canvas.toDataURL('image/png');
                    break;
                case 'jpg':
                    link.href = canvas.toDataURL('image/jpeg', this.currentQuality / 100);
                    break;
                case 'webp':
                    link.href = canvas.toDataURL('image/webp', this.currentQuality / 100);
                    break;
                default:
                    link.href = canvas.toDataURL('image/png');
            }

            link.download = fileName;
            link.click();

            this.showNotification(`Image downloaded as ${this.currentFormat.toUpperCase()}!`, 'success');
        } catch (error) {
            console.error('Download error:', error);
            this.showNotification(`Download failed: ${error.message}`, 'error');
        }
    }

    /**
     * Download all images
     */
    async downloadAllImages() {
        if (this.generatedImages.length === 0) {
            this.showNotification('No images to download', 'warning');
            return;
        }

        if (this.generatedImages.length === 1) {
            await this.downloadSingleImage(this.generatedImages[0].id);
        } else {
            this.showNotification(`Downloading ${this.generatedImages.length} images...`, 'info');

            // Download each image with delay
            for (let i = 0; i < this.generatedImages.length; i++) {
                setTimeout(() => {
                    this.downloadSingleImage(this.generatedImages[i].id);
                }, i * 500);
            }
        }
    }

    /**
     * Download selected images
     */
    async downloadSelectedImages() {
        if (this.selectedImages.size === 0) {
            this.showNotification('Please select images to download', 'warning');
            return;
        }

        const selectedImageIds = Array.from(this.selectedImages);

        if (selectedImageIds.length === 1) {
            await this.downloadSingleImage(selectedImageIds[0]);
        } else {
            this.showNotification(`Downloading ${selectedImageIds.length} images...`, 'info');

            selectedImageIds.forEach((imageId, index) => {
                setTimeout(() => {
                    this.downloadSingleImage(imageId);
                }, index * 500);
            });
        }
    }

    /**
     * Download images as ZIP (placeholder - requires server-side implementation)
     */
    async downloadAsZip() {
        if (this.generatedImages.length === 0) {
            this.showNotification('No images to download', 'warning');
            return;
        }

        this.showNotification(`Creating ZIP with ${this.generatedImages.length} images...`, 'info');

        try {
            // Prepare image data
            const imageData = this.generatedImages.map(img => ({
                id: img.id,
                url: img.url,
                prompt: img.prompt
            }));

            // Call backend API to create ZIP
            const response = await fetch('/api/export/download-zip', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({
                    images: imageData,
                    format: this.currentFormat,
                    quality: this.currentQuality,
                    resolution: this.currentResolution
                })
            });

            if (!response.ok) {
                throw new Error('Failed to create ZIP file');
            }

            // Download ZIP file
            const blob = await response.blob();
            const url = window.URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = url;
            link.download = `mind2deck_images_${Date.now()}.zip`;
            link.click();
            window.URL.revokeObjectURL(url);

            this.showNotification('ZIP file downloaded successfully!', 'success');
        } catch (error) {
            console.error('ZIP download error:', error);
            this.showNotification(`ZIP creation failed: ${error.message}`, 'error');
        }
    }

    /**
     * Create canvas from image URL
     */
    async createCanvasFromImage(imageUrl) {
        return new Promise((resolve, reject) => {
            const img = new Image();
            img.crossOrigin = 'anonymous';

            img.onload = () => {
                const canvas = document.createElement('canvas');
                const ctx = canvas.getContext('2d');

                // Parse resolution
                const [width, height] = this.currentResolution.split('x').map(Number);
                canvas.width = width;
                canvas.height = height;

                // Draw image
                ctx.drawImage(img, 0, 0, width, height);

                // Add watermark if needed
                this.addWatermark(ctx, canvas);

                resolve(canvas);
            };

            img.onerror = () => {
                reject(new Error('Failed to load image'));
            };

            img.src = imageUrl;
        });
    }

    /**
     * Add watermark to canvas
     */
    addWatermark(ctx, canvas) {
        ctx.fillStyle = 'rgba(255, 255, 255, 0.3)';
        ctx.font = 'bold 18px Arial';
        ctx.textAlign = 'right';
        ctx.textBaseline = 'bottom';

        const text = 'MIND2DECK';
        const padding = 20;

        ctx.fillText(text, canvas.width - padding, canvas.height - padding);
    }

    /**
     * Generate file name
     */
    generateFileName(format) {
        const timestamp = new Date().toISOString().split('T')[0];
        const random = Math.random().toString(36).substring(7);

        let extension = 'png';
        switch (format) {
            case 'jpg':
                extension = 'jpg';
                break;
            case 'webp':
                extension = 'webp';
                break;
        }

        return `mind2deck_${timestamp}_${random}.${extension}`;
    }

    /**
     * Show notification
     */
    showNotification(message, type = 'info') {
        const notification = document.createElement('div');
        notification.className = `notification notification-${type}`;

        const icons = {
            success: 'check-circle',
            error: 'times-circle',
            warning: 'exclamation-circle',
            info: 'info-circle'
        };

        const colors = {
            success: { bg: 'rgba(0, 255, 0, 0.1)', border: '#00FF00', text: '#00FF00' },
            error: { bg: 'rgba(255, 0, 0, 0.1)', border: '#FF0000', text: '#FF0000' },
            warning: { bg: 'rgba(255, 165, 0, 0.1)', border: '#FFA500', text: '#FFA500' },
            info: { bg: 'rgba(0, 217, 255, 0.1)', border: '#00D9FF', text: '#00D9FF' }
        };

        const color = colors[type] || colors.info;

        notification.innerHTML = `
            <i class="fas fa-${icons[type]}"></i>
            <span>${message}</span>
        `;

        notification.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            background: ${color.bg};
            border: 1px solid ${color.border};
            border-radius: 8px;
            padding: 1rem 1.5rem;
            display: flex;
            align-items: center;
            gap: 0.75rem;
            z-index: 9999;
            transform: translateX(150%);
            transition: transform 0.3s ease;
            backdrop-filter: blur(10px);
            color: ${color.text};
            font-weight: 500;
        `;

        document.body.appendChild(notification);

        // Animate in
        setTimeout(() => {
            notification.style.transform = 'translateX(0)';
        }, 10);

        // Remove after 3 seconds
        setTimeout(() => {
            notification.style.transform = 'translateX(150%)';
            setTimeout(() => notification.remove(), 300);
        }, 3000);
    }
}

// Initialize on document ready
document.addEventListener('DOMContentLoaded', () => {
    window.imageDownloadManager = new ImageDownloadManager();
});
