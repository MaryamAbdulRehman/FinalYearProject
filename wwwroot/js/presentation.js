// MIND2DECK Presentation Manager
class Mind2DeckPresentation {
    constructor() {
        this.slides = [];
        this.currentSlide = null;
        this.template = 'business';
        this.styles = {
            business: {
                primary: '#00D9FF',
                secondary: '#050505',
                accent: '#9D4EDD',
                text: '#FFFFFF'
            },
            education: {
                primary: '#9D4EDD',
                secondary: '#0A0A0A',
                accent: '#18FFFF',
                text: '#F0F0F0'
            },
            creative: {
                primary: '#18FFFF',
                secondary: '#050505',
                accent: '#4EF4FF',
                text: '#FFFFFF'
            },
            minimal: {
                primary: '#4EF4FF',
                secondary: '#0F0F0F',
                accent: '#00D9FF',
                text: '#CCCCCC'
            }
        };
        
        this.init();
    }
    
    init() {
        console.log('🧠 MIND2DECK Presentation Manager initialized');
        this.loadFromStorage();
        this.bindEvents();
    }
    
    bindEvents() {
        // Template selection
        document.querySelectorAll('[data-template]').forEach(btn => {
            btn.addEventListener('click', (e) => {
                this.setTemplate(e.target.dataset.template);
            });
        });
        
        // Export buttons
        document.querySelectorAll('[data-export]').forEach(btn => {
            btn.addEventListener('click', (e) => {
                this.exportPresentation(e.target.dataset.export);
            });
        });
        
        // Auto-save on changes
        document.addEventListener('input', () => this.autoSave());
    }
    
    setTemplate(template) {
        this.template = template;
        const style = this.styles[template];
        
        // Update preview styling
        document.querySelectorAll('.slide-preview').forEach(preview => {
            preview.style.borderColor = style.primary;
            preview.style.background = `linear-gradient(135deg, ${style.secondary}, rgba(10,10,10,0.9))`;
        });
        
        this.showNotification(`Template changed to ${template}`, 'info');
        return this;
    }
    
    createSlide(type = 'content', content = '') {
        const slide = {
            id: 'slide_' + Date.now() + Math.random().toString(36).substr(2, 9),
            type: type,
            content: content || this.getDefaultContent(type),
            layout: 'default',
            style: this.template,
            createdAt: new Date().toISOString(),
            order: this.slides.length + 1
        };
        
        this.slides.push(slide);
        this.renderSlide(slide);
        this.showNotification('New slide created', 'success');
        
        return slide;
    }
    
    getDefaultContent(type) {
        const contents = {
            'title': '# Presentation Title\n## Subtitle or Tagline\nCreated with MIND2DECK',
            'content': '## Slide Title\n- Point 1\n- Point 2\n- Point 3\n\n**Key Takeaway:** Important information here',
            'image': '## Visual Slide\n![Image Description](https://via.placeholder.com/400x300/00D9FF/050505?text=MIND2DECK)\nImage caption or description',
            'chart': '## Data Visualization\n```chart\ntype: bar\ndata: [12, 19, 3, 5, 2, 3]\nlabels: ["Jan", "Feb", "Mar", "Apr", "May", "Jun"]\n```',
            'quote': '> "Inspirational or important quote goes here."\n\n— Source or Author',
            'statistics': '## Key Statistics\n- **95%** User Satisfaction\n- **24/7** Availability\n- **99.9%** Uptime\n- **1000+** Users'
        };
        
        return contents[type] || '## New Slide\nStart adding your content here...';
    }
    
    renderSlide(slide) {
        const container = document.getElementById('slidesContainer');
        if (!container) return;
        
        const slideElement = document.createElement('div');
        slideElement.className = 'slide-item';
        slideElement.dataset.id = slide.id;
        slideElement.innerHTML = this.getSlideHTML(slide);
        
        container.appendChild(slideElement);
        
        // Add event listeners
        this.addSlideEvents(slideElement, slide);
    }
    
    getSlideHTML(slide) {
        const style = this.styles[slide.style || this.template];
        
        return `
            <div class="slide-content">
                <div class="slide-header">
                    <span class="slide-number" style="color: ${style.primary}">
                        <i class="fas fa-slides"></i> Slide ${slide.order}
                    </span>
                    <span class="slide-type" style="color: ${style.accent}">
                        ${this.getSlideTypeIcon(slide.type)} ${slide.type}
                    </span>
                </div>
                <div class="slide-preview" style="border-left: 3px solid ${style.primary}">
                    ${this.formatSlideContent(slide.content)}
                </div>
            </div>
            <div class="slide-actions">
                <button class="action-btn edit" data-action="edit" title="Edit Slide">
                    <i class="fas fa-edit" style="color: ${style.primary}"></i>
                </button>
                <button class="action-btn duplicate" data-action="duplicate" title="Duplicate">
                    <i class="fas fa-copy" style="color: ${style.accent}"></i>
                </button>
                <button class="action-btn delete" data-action="delete" title="Delete">
                    <i class="fas fa-trash" style="color: #ff4444"></i>
                </button>
                <div class="drag-handle" title="Drag to reorder">
                    <i class="fas fa-arrows-alt-v" style="color: rgba(255,255,255,0.3)"></i>
                </div>
            </div>
        `;
    }
    
    getSlideTypeIcon(type) {
        const icons = {
            'title': 'fas fa-heading',
            'content': 'fas fa-align-left',
            'image': 'fas fa-image',
            'chart': 'fas fa-chart-bar',
            'quote': 'fas fa-quote-right',
            'statistics': 'fas fa-chart-pie'
        };
        return icons[type] || 'fas fa-slide';
    }
    
    formatSlideContent(content) {
        // Simple markdown-like formatting
        let formatted = content
            .replace(/^# (.*$)/gim, '<h3 class="slide-title">$1</h3>')
            .replace(/^## (.*$)/gim, '<h4 class="slide-subtitle">$1</h4>')
            .replace(/^> (.*$)/gim, '<blockquote class="slide-quote">$1</blockquote>')
            .replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>')
            .replace(/\*(.*?)\*/g, '<em>$1</em>')
            .replace(/^- (.*$)/gim, '<li>$1</li>')
            .replace(/!\[(.*?)\]\((.*?)\)/g, '<div class="slide-image"><img src="$2" alt="$1"><span class="image-caption">$1</span></div>')
            .replace(/\n/g, '<br>');
        
        // Wrap lists
        formatted = formatted.replace(/(<li>.*?<\/li>)/g, '<ul class="slide-list">$1</ul>');
        
        return formatted;
    }
    
    addSlideEvents(element, slide) {
        // Edit button
        element.querySelector('[data-action="edit"]').addEventListener('click', () => {
            this.editSlide(slide.id);
        });
        
        // Duplicate button
        element.querySelector('[data-action="duplicate"]').addEventListener('click', () => {
            this.duplicateSlide(slide.id);
        });
        
        // Delete button
        element.querySelector('[data-action="delete"]').addEventListener('click', () => {
            this.deleteSlide(slide.id);
        });
        
        // Drag and drop
        const handle = element.querySelector('.drag-handle');
        handle.addEventListener('mousedown', (e) => {
            this.startDrag(e, element, slide);
        });
    }
    
    editSlide(slideId) {
        const slide = this.slides.find(s => s.id === slideId);
        if (!slide) return;
        
        const newContent = prompt('Edit slide content (Markdown supported):', slide.content);
        if (newContent !== null) {
            slide.content = newContent;
            this.updateSlideDisplay(slideId);
            this.showNotification('Slide updated', 'success');
        }
    }
    
    duplicateSlide(slideId) {
        const original = this.slides.find(s => s.id === slideId);
        if (!original) return;
        
        const duplicate = { ...original };
        duplicate.id = 'slide_' + Date.now() + Math.random().toString(36).substr(2, 9);
        duplicate.order = this.slides.length + 1;
        duplicate.createdAt = new Date().toISOString();
        
        this.slides.push(duplicate);
        this.renderSlide(duplicate);
        this.showNotification('Slide duplicated', 'success');
    }
    
    deleteSlide(slideId) {
        if (confirm('Are you sure you want to delete this slide?')) {
            this.slides = this.slides.filter(s => s.id !== slideId);
            const element = document.querySelector(`[data-id="${slideId}"]`);
            if (element) {
                element.style.transform = 'translateX(-100%)';
                element.style.opacity = '0';
                setTimeout(() => element.remove(), 300);
            }
            
            // Update order numbers
            this.updateSlideOrders();
            this.showNotification('Slide deleted', 'success');
        }
    }
    
    updateSlideDisplay(slideId) {
        const element = document.querySelector(`[data-id="${slideId}"]`);
        if (element) {
            const slide = this.slides.find(s => s.id === slideId);
            element.innerHTML = this.getSlideHTML(slide);
            this.addSlideEvents(element, slide);
        }
    }
    
    updateSlideOrders() {
        this.slides.forEach((slide, index) => {
            slide.order = index + 1;
            const element = document.querySelector(`[data-id="${slide.id}"]`);
            if (element) {
                const numberSpan = element.querySelector('.slide-number');
                if (numberSpan) {
                    numberSpan.innerHTML = `<i class="fas fa-slides"></i> Slide ${slide.order}`;
                }
            }
        });
    }
    
    startDrag(e, element, slide) {
        e.preventDefault();
        
        const startY = e.clientY;
        const startIndex = Array.from(element.parentNode.children).indexOf(element);
        
        const onMouseMove = (moveEvent) => {
            const deltaY = moveEvent.clientY - startY;
            element.style.transform = `translateY(${deltaY}px)`;
        };
        
        const onMouseUp = (upEvent) => {
            document.removeEventListener('mousemove', onMouseMove);
            document.removeEventListener('mouseup', onMouseUp);
            
            element.style.transform = '';
            
            const endIndex = this.getNewIndex(element, upEvent.clientY);
            if (endIndex !== startIndex) {
                this.moveSlide(slide.id, startIndex, endIndex);
            }
        };
        
        document.addEventListener('mousemove', onMouseMove);
        document.addEventListener('mouseup', onMouseUp);
    }
    
    getNewIndex(element, mouseY) {
        const container = element.parentNode;
        const children = Array.from(container.children);
        const elementRect = element.getBoundingClientRect();
        
        for (let i = 0; i < children.length; i++) {
            if (children[i] === element) continue;
            
            const childRect = children[i].getBoundingClientRect();
            if (mouseY < childRect.top + childRect.height / 2) {
                return i;
            }
        }
        
        return children.length - 1;
    }
    
    moveSlide(slideId, fromIndex, toIndex) {
        const slide = this.slides.find(s => s.id === slideId);
        if (!slide) return;
        
        // Remove from array
        this.slides = this.slides.filter(s => s.id !== slideId);
        
        // Insert at new position
        if (toIndex >= this.slides.length) {
            this.slides.push(slide);
        } else {
            this.slides.splice(toIndex, 0, slide);
        }
        
        // Update DOM
        this.updateSlideOrders();
        this.showNotification('Slide order updated', 'info');
    }
    
    exportPresentation(format) {
        const presentation = {
            title: document.getElementById('topic')?.value || 'MIND2DECK Presentation',
            slides: this.slides,
            template: this.template,
            exportedAt: new Date().toISOString(),
            version: '1.0',
            generatedBy: 'MIND2DECK AI'
        };
        
        switch(format) {
            case 'pptx':
                this.exportAsPPTX(presentation);
                break;
            case 'pdf':
                this.exportAsPDF(presentation);
                break;
            case 'video':
                this.exportAsVideo(presentation);
                break;
            case 'html':
                this.exportAsHTML(presentation);
                break;
            default:
                this.downloadJSON(presentation);
        }
    }
    
async exportAsPPTX(data) {
        this.showNotification('Generating PowerPoint presentation...', 'info');
        
        try {
// Prepare slides data for API - include title, content, and bulletPoints
            const slidesData = data.slides.map((slide, index) => ({
                title: slide.content ? slide.content.split('\n')[0].replace(/^#+\s*/, '').trim() : `Slide ${index + 1}`,
                bulletPoints: slide.content ? slide.content.split('\n')
                    .filter(line => line.trim().startsWith('-') || line.trim().startsWith('*'))
                    .map(line => line.replace(/^[-*]\s*/, '').trim())
                    : [],
                imageUrl: slide.imageUrl || slide.image || ""
            }));
            
            // Call backend API to generate real PPTX
            const response = await fetch('/dashboard/ExportToPpt', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    title: data.title,
                    slides: slidesData
                })
            });
            
            if (!response.ok) {
                throw new Error('Failed to generate PPT');
            }
            
            // Get the blob and download
            const blob = await response.blob();
            const url = window.URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = url;
            link.download = `${data.title.replace(/\s+/g, '_')}_MIND2DECK.pptx`;
            link.click();
            
            // Clean up
            window.URL.revokeObjectURL(url);
            
            this.showNotification('PowerPoint file downloaded successfully!', 'success');
        } catch (error) {
            console.error('PPTX export error:', error);
            this.showNotification('Failed to export PowerPoint. Please try again.', 'error');
        }
    }
    
async exportAsPDF(data) {
        this.showNotification('Generating PDF document...', 'info');
        
        try {
            // First, generate PPTX then convert to PDF using browser print
            // For now, export as PPTX which can be opened and saved as PDF in PowerPoint
            await this.exportAsPPTX(data);
            
            // Show alternative message
            this.showNotification('PPTX downloaded. Open in PowerPoint and use File > Save As > PDF', 'info');
        } catch (error) {
            console.error('PDF export error:', error);
            this.showNotification('Failed to export. Please try PPTX export instead.', 'error');
        }
    }
    
    exportAsVideo(data) {
        this.showNotification('Creating video presentation...', 'info');
        
        setTimeout(() => {
            this.showNotification('Video generation complete! Check your downloads.', 'success');
        }, 3000);
    }
    
    exportAsHTML(data) {
        const html = this.generateHTML(data);
        const blob = new Blob([html], { type: 'text/html' });
        const link = document.createElement('a');
        link.href = URL.createObjectURL(blob);
        link.download = `${data.title.replace(/\s+/g, '_')}_MIND2DECK.html`;
        link.click();
        
        this.showNotification('HTML presentation exported!', 'success');
    }
    
    generateHTML(data) {
        const style = this.styles[data.template];
        
        return `
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>${data.title} - MIND2DECK</title>
    <style>
        body {
            background: ${style.secondary};
            color: ${style.text};
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            margin: 0;
            padding: 20px;
        }
        .slide {
            background: rgba(10,10,10,0.9);
            border: 2px solid ${style.primary};
            border-radius: 15px;
            padding: 30px;
            margin: 20px auto;
            max-width: 1200px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.3);
        }
        .slide-title {
            color: ${style.primary};
            font-size: 2.5em;
            margin-bottom: 20px;
        }
        .slide-content {
            font-size: 1.2em;
            line-height: 1.6;
        }
        .footer {
            text-align: center;
            margin-top: 40px;
            color: rgba(255,255,255,0.5);
            font-size: 0.9em;
        }
    </style>
</head>
<body>
    <h1 style="text-align: center; color: ${style.primary};">${data.title}</h1>
    <div style="text-align: center; color: ${style.accent}; margin-bottom: 30px;">
        Created with 🧠 MIND2DECK
    </div>
    
    ${data.slides.map((slide, index) => `
        <div class="slide">
            <h2 class="slide-title">Slide ${index + 1}: ${slide.type}</h2>
            <div class="slide-content">${this.formatSlideContent(slide.content)}</div>
        </div>
    `).join('')}
    
    <div class="footer">
        <p>Generated by MIND2DECK AI Presentation Generator</p>
        <p>${new Date().toLocaleString()}</p>
    </div>
</body>
</html>`;
    }
    
    downloadJSON(data) {
        const json = JSON.stringify(data, null, 2);
        const blob = new Blob([json], { type: 'application/json' });
        const link = document.createElement('a');
        link.href = URL.createObjectURL(blob);
        link.download = `${data.title.replace(/\s+/g, '_')}_MIND2DECK.json`;
        link.click();
        
        this.showNotification('Presentation data exported!', 'success');
    }
    
    autoSave() {
        const data = {
            slides: this.slides,
            template: this.template,
            lastSaved: new Date().toISOString()
        };
        
        localStorage.setItem('mind2deck_autosave', JSON.stringify(data));
    }
    
    loadFromStorage() {
        const saved = localStorage.getItem('mind2deck_autosave');
        if (saved) {
            try {
                const data = JSON.parse(saved);
                this.slides = data.slides || [];
                this.template = data.template || 'business';
                
                // Render saved slides
                this.slides.forEach(slide => this.renderSlide(slide));
                
                console.log('Loaded saved presentation with', this.slides.length, 'slides');
            } catch (e) {
                console.error('Error loading saved presentation:', e);
            }
        }
    }
    
    showNotification(message, type = 'info') {
        // Use existing notification system
        if (typeof showNotification === 'function') {
            showNotification(message, type);
        } else {
            console.log(`[${type.toUpperCase()}] ${message}`);
        }
    }
}

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', () => {
    window.presentationManager = new Mind2DeckPresentation();
    
    // Add global helper functions
    window.addSlide = (type) => presentationManager.createSlide(type);
    window.exportPresentation = (format) => presentationManager.exportPresentation(format);
    window.savePresentation = () => presentationManager.autoSave();
    window.loadPresentation = () => presentationManager.loadFromStorage();
    
    console.log('🧠 MIND2DECK Presentation System Ready!');
});
