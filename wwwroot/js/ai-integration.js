class AIPresentationGenerator {
    constructor() {
        this.init();
    }

    init() {
        if (window.location.pathname.includes('/Dashboard/PresentationEditor')) {
            this.loadAIGeneratedSlides();
        }
    }

    loadAIGeneratedSlides() {
        const generatedSlides = document.getElementById('generatedSlidesData')?.value;
        if (generatedSlides && window.presentationManager) {
            try {
                const slides = JSON.parse(generatedSlides);
                console.log('Loading', slides.length, 'HuggingFace AI-generated slides');
                
                const container = document.getElementById('slidesContainer');
                if (container) container.innerHTML = '';
                
                slides.forEach((slide, index) => {
                    let content = `## ${slide.title}\n\n`;
                    
                    if (slide.bulletPoints && slide.bulletPoints.length > 0) {
                        slide.bulletPoints.forEach(point => {
                            content += `- ${point}\n`;
                        });
                    }
                    
                    if (slide.content) {
                        content += `\n${slide.content}`;
                    }
                    
                    if (slide.imageUrl && slide.imageUrl !== '') {
                        content += `\n\n![Generated Image](${slide.imageUrl})`;
                    }
                    
                    window.presentationManager.createSlide('content', content);
                });
                
                const titleInput = document.getElementById('presentationTitle');
                if (titleInput) {
                    titleInput.value = document.getElementById('presentationTitleData')?.value || 'AI Generated Presentation';
                }
                
                this.showNotification(`✅ HuggingFace AI generated ${slides.length} slides successfully!`, 'success');
                
                const topic = document.getElementById('topicData')?.value;
                const template = document.getElementById('templateData')?.value;
                if (topic) {
                    console.log(`Topic: ${topic}, Template: ${template}`);
                }
            } catch (error) {
                console.error('Error loading AI slides:', error);
                this.showNotification('❌ Error loading AI slides', 'error');
            }
        } else {
            console.log('No AI slides to load or presentation manager not ready');
        }
    }

    showNotification(message, type) {
        if (typeof showNotification === 'function') {
            showNotification(message, type);
        } else {
            const notification = document.createElement('div');
            notification.className = `notification notification-${type}`;
            notification.textContent = message;
            notification.style.cssText = `
                position: fixed;
                top: 100px;
                right: 20px;
                padding: 1rem 1.5rem;
                background: ${type === 'success' ? '#00FF00' : type === 'error' ? '#ff4444' : '#00D9FF'};
                color: #fff;
                border-radius: 8px;
                z-index: 2000;
                animation: slideIn 0.3s ease;
            `;
            
            document.body.appendChild(notification);
            
            setTimeout(() => {
                notification.style.animation = 'slideOut 0.3s ease';
                setTimeout(() => notification.remove(), 300);
            }, 3000);
        }
    }
}

document.addEventListener('DOMContentLoaded', () => {
    window.aiGenerator = new AIPresentationGenerator();
    
    if (!document.getElementById('ai-animation-styles')) {
        const style = document.createElement('style');
        style.id = 'ai-animation-styles';
        style.textContent = `
            @keyframes slideIn {
                from {
                    transform: translateX(400px);
                    opacity: 0;
                }
                to {
                    transform: translateX(0);
                    opacity: 1;
                }
            }
            
            @keyframes slideOut {
                from {
                    transform: translateX(0);
                    opacity: 1;
                }
                to {
                    transform: translateX(400px);
                    opacity: 0;
                }
            }
            
            .notification {
                font-family: 'Poppins', sans-serif;
                font-weight: 500;
                box-shadow: 0 10px 30px rgba(0,0,0,0.3);
                border: 1px solid rgba(255,255,255,0.1);
                backdrop-filter: blur(10px);
            }
            
            .notification-success {
                background: linear-gradient(135deg, #00FF00, #00CC00) !important;
            }
            
            .notification-error {
                background: linear-gradient(135deg, #ff4444, #cc0000) !important;
            }
            
            .notification-info {
                background: linear-gradient(135deg, #00D9FF, #0099CC) !important;
            }
        `;
        document.head.appendChild(style);
    }
});