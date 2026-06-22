class Starfield {
    constructor(canvasId) {
        this.canvas = document.getElementById(canvasId);
        if (!this.canvas) return;
        
        this.ctx = this.canvas.getContext('2d');
        this.stars = [];
        this.starCount = 500;
        this.speed = 0.5;
        this.twinkleSpeed = 0.02;
        
        this.init();
        this.animate();
        
        window.addEventListener('resize', () => this.init());
    }
    
    init() {
        this.canvas.width = window.innerWidth;
        this.canvas.height = window.innerHeight;
        this.stars = [];
        
        for (let i = 0; i < this.starCount; i++) {
            this.stars.push({
                x: Math.random() * this.canvas.width,
                y: Math.random() * this.canvas.height,
                size: Math.random() * 3 + 1,
                speed: Math.random() * this.speed + 0.1,
                brightness: Math.random(),
                pulseDirection: Math.random() > 0.5 ? 1 : -1
            });
        }
    }
    
    animate() {
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);
        
        // Draw gradient background
        const gradient = this.ctx.createRadialGradient(
            this.canvas.width / 2,
            this.canvas.height / 2,
            0,
            this.canvas.width / 2,
            this.canvas.height / 2,
            Math.max(this.canvas.width, this.canvas.height) / 2
        );
        
        gradient.addColorStop(0, 'rgba(5, 5, 5, 0.3)');
        gradient.addColorStop(0.5, 'rgba(0, 13, 26, 0.2)');
        gradient.addColorStop(1, 'rgba(0, 0, 0, 0.5)');
        
        this.ctx.fillStyle = gradient;
        this.ctx.fillRect(0, 0, this.canvas.width, this.canvas.height);
        
        // Draw and update stars
        for (const star of this.stars) {
            // Update star position
            star.y += star.speed;
            
            // Wrap around
            if (star.y > this.canvas.height) {
                star.y = 0;
                star.x = Math.random() * this.canvas.width;
            }
            
            // Twinkle effect
            star.brightness += star.pulseDirection * this.twinkleSpeed;
            if (star.brightness > 1 || star.brightness < 0.3) {
                star.pulseDirection *= -1;
            }
            
            // Draw star
            const opacity = star.brightness;
            const color = this.getStarColor(star.size);
            
            this.ctx.beginPath();
            this.ctx.arc(star.x, star.y, star.size, 0, Math.PI * 2);
            
            // Create star glow
            const gradientGlow = this.ctx.createRadialGradient(
                star.x, star.y, 0,
                star.x, star.y, star.size * 3
            );
            
            gradientGlow.addColorStop(0, this.getStarColorWithOpacity(color, opacity));
            gradientGlow.addColorStop(0.5, this.getStarColorWithOpacity(color, opacity * 0.5));
            gradientGlow.addColorStop(1, 'transparent');
            
            this.ctx.fillStyle = gradientGlow;
            this.ctx.fill();
            
            // Draw shooting stars occasionally
            if (Math.random() < 0.0005) {
                this.drawShootingStar(star.x, star.y);
            }
        }
        
        // Draw nebula-like effects
        this.drawNebula();
        
        requestAnimationFrame(() => this.animate());
    }
    
    getStarColor(size) {
        // All stars are white now
        return 'rgba(255, 255, 255, 0.9)';
    }

    getStarColorWithOpacity(colorString, opacity) {
        // Extract the base color and replace opacity
        return colorString.replace(/[\d.]+\)/, opacity + ')');
    }
    
    drawShootingStar(x, y) {
        this.ctx.save();
        this.ctx.beginPath();
        this.ctx.moveTo(x, y);
        this.ctx.lineTo(x - 100, y - 50);
        
        const gradientStar = this.ctx.createLinearGradient(x, y, x - 100, y - 50);
        gradientStar.addColorStop(0, 'rgba(0, 217, 255, 1)');
        gradientStar.addColorStop(0.5, 'rgba(24, 255, 255, 0.5)');
        gradientStar.addColorStop(1, 'transparent');
        
        this.ctx.strokeStyle = gradientStar;
        this.ctx.lineWidth = 2;
        this.ctx.stroke();
        this.ctx.restore();
    }
    
    drawNebula() {
        for (let i = 0; i < 3; i++) {
            const x = Math.random() * this.canvas.width;
            const y = Math.random() * this.canvas.height;
            const radius = Math.random() * 200 + 100;
            
            const gradientNebula = this.ctx.createRadialGradient(
                x, y, 0,
                x, y, radius
            );
            
            const colorIndex = Math.floor(Math.random() * 3);
            const colors = [
                ['rgba(0, 217, 255, 0.02)', 'rgba(157, 78, 221, 0.01)', 'transparent'],
                ['rgba(157, 78, 221, 0.02)', 'rgba(0, 217, 255, 0.01)', 'transparent'],
                ['rgba(24, 255, 255, 0.02)', 'rgba(78, 244, 255, 0.01)', 'transparent']
            ];
            
            gradientNebula.addColorStop(0, colors[colorIndex][0]);
            gradientNebula.addColorStop(0.5, colors[colorIndex][1]);
            gradientNebula.addColorStop(1, colors[colorIndex][2]);
            
            this.ctx.fillStyle = gradientNebula;
            this.ctx.beginPath();
            this.ctx.arc(x, y, radius, 0, Math.PI * 2);
            this.ctx.fill();
        }
    }
}

// Initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', () => {
    new Starfield('starfield');
});
