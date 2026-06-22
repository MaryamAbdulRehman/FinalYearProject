using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace FYPProject.Services
{
    public class HuggingFaceTextGenerationService : ITextGenerationService
    {
        private readonly ILogger<HuggingFaceTextGenerationService> _logger;

        public HuggingFaceTextGenerationService(ILogger<HuggingFaceTextGenerationService> logger)
        {
            _logger = logger;
        }

        public Task<PresentationContent> GeneratePresentationContentAsync(string topic, int slideCount, string? description = null)
        {
            _logger.LogInformation($"Generating presentation for topic: {topic}, requested slides: {slideCount}");

            var content = new PresentationContent
            {
                Title = $"{topic}",
                Slides = new List<Slide>()
            };

            // Get topic-specific slide content
            var availableSlides = GetTopicSlides(topic, slideCount);
            
            // Ensure we return exactly the requested number of slides by looping if necessary
            for (int i = 0; i < slideCount; i++)
            {
                var template = availableSlides[i % availableSlides.Count];
                var newSlide = new Slide
                {
                    Title = template.Title,
                    Content = template.Content,
                    BulletPoints = new List<string>(template.BulletPoints ?? new List<string>())
                };
                
                // Add a small variation to repeated titles if looping
                if (i >= availableSlides.Count)
                {
                    newSlide.Title += $" (Part { (i / availableSlides.Count) + 1 })";
                }
                
                content.Slides.Add(newSlide);
            }

            return Task.FromResult(content);
        }

        private List<Slide> GetTopicSlides(string topic, int slideCount)
        {
            topic = topic.ToLower().Trim();
            
            if (topic.Contains("digital marketing"))
            {
                return GetDigitalMarketingSlides(topic, slideCount);
            }
            else if (topic.Contains("project management"))
            {
                return GetProjectManagementSlides(topic, slideCount);
            }
            else if (topic.Contains("artificial intelligence") || topic.Contains("ai"))
            {
                return GetAISlides(topic, slideCount);
            }
            else if (topic.Contains("civic") || topic.Contains("youth") || topic.Contains("civis"))
            {
                return GetCivicYouthSlides(topic, slideCount);
            }
            else if (topic.Contains("leadership"))
            {
                return GetLeadershipSlides(topic, slideCount);
            }
            else if (topic.Contains("communication"))
            {
                return GetCommunicationSlides(topic, slideCount);
            }
            else if (topic.Contains("entrepreneurship"))
            {
                return GetEntrepreneurshipSlides(topic, slideCount);
            }
            else if (topic.Contains("psychology"))
            {
                return GetPsychologySlides(topic, slideCount);
            }
            else if (topic.Contains("sustainability"))
            {
                return GetSustainabilitySlides(topic, slideCount);
            }
            else if (topic.Contains("marketing"))
            {
                return GetMarketingSlides(topic, slideCount);
            }
            else if (topic.Contains("finance"))
            {
                return GetFinanceSlides(topic, slideCount);
            }
            else if (topic.Contains("healthcare"))
            {
                return GetHealthcareSlides(topic, slideCount);
            }
            else if (topic.Contains("education"))
            {
                return GetEducationSlides(topic, slideCount);
            }
else if (topic.Contains("technology"))
            {
                return GetTechnologySlides(topic, slideCount);
            }
else if (topic.Contains("data science"))
            {
                return GetTechnologySlides(topic, slideCount);
            }
            else if (topic.Contains("machine learning") || topic.Contains("ml"))
            {
                return GetAISlides(topic, slideCount);
            }
            else if (topic.Contains("deep learning"))
            {
                return GetAISlides(topic, slideCount);
            }
            else if (topic.Contains("cloud computing"))
            {
                return GetTechnologySlides(topic, slideCount);
            }
            else if (topic.Contains("cyber") || topic.Contains("security"))
            {
                return GetTechnologySlides(topic, slideCount);
            }
            else if (topic.Contains("blockchain"))
            {
                return GetTechnologySlides(topic, slideCount);
            }
            else if (topic.Contains("iot") || topic.Contains("internet of things"))
            {
                return GetTechnologySlides(topic, slideCount);
            }
            else if (topic.Contains("web develop"))
            {
                return GetTechnologySlides(topic, slideCount);
            }
            else if (topic.Contains("mobile develop") || topic.Contains("app develop"))
            {
                return GetTechnologySlides(topic, slideCount);
            }
            else if (topic.Contains("database") || topic.Contains("db"))
            {
                return GetTechnologySlides(topic, slideCount);
            }
            else if (topic.Contains("software engineer"))
            {
                return GetTechnologySlides(topic, slideCount);
            }
            else if (topic.Contains("network"))
            {
                return GetTechnologySlides(topic, slideCount);
            }
            else if (topic.Contains("environment") || topic.Contains("climate"))
            {
                return GetSustainabilitySlides(topic, slideCount);
            }
            else if (topic.Contains("physics"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("chemistry"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("biology"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("civil engineer"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("mechanical engineer"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("electrical engineer"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("political") || topic.Contains("international"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("sociology"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("philosophy"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("history"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("literature"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("e-learn") || topic.Contains("online learn"))
            {
                return GetEducationSlides(topic, slideCount);
            }
            else if (topic.Contains("supply chain"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("business analyst"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("strategic"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("organizational"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("human resource") || topic.Contains("hr"))
            {
                return GetGenericSlides(topic, slideCount);
            }
            else if (topic.Contains("public health"))
            {
                return GetHealthcareSlides(topic, slideCount);
            }
            else if (topic.Contains("nursing"))
            {
                return GetHealthcareSlides(topic, slideCount);
            }
            else if (topic.Contains("special education"))
            {
                return GetEducationSlides(topic, slideCount);
            }
            else
            {
                return GetGenericSlides(topic, slideCount);
            }
        }

        private List<Slide> GetDigitalMarketingSlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Digital Marketing",
                    Content = "Digital marketing encompasses all marketing efforts that use an electronic device or the internet. Businesses leverage digital channels such as search engines, social media, email, and other websites to connect with current and prospective customers. It has fundamentally transformed how companies interact with their audience, moving beyond traditional boundaries to create real-time engagement and measurable growth.",
                    BulletPoints = new List<string>
                    {
                        "Global reach and real-time customer connection",
                        "Leveraging search engines, social media, and email",
                        "Data-driven strategies for brand awareness",
                        "High-impact lead generation and engagement"
                    }
                },
                new Slide
                {
                    Title = $"Core Digital Marketing Channels",
                    BulletPoints = new List<string>
                    {
                        "Search Engine Optimization (SEO): Improving website visibility in search results",
                        "Pay-Per-Click (PPC): Paid advertising where advertisers pay each time their ad is clicked",
                        "Content Marketing: Creating and distributing valuable, relevant content to attract audiences",
                        "Social Media Marketing: Using social platforms to connect with audiences and build brands",
                        "Email Marketing: Sending commercial messages to groups of people via email",
                        "Affiliate Marketing: Partnering with other businesses to promote products"
                    }
                },
                new Slide
                {
                    Title = $"Benefits of Digital Marketing",
                    BulletPoints = new List<string>
                    {
                        "Global reach: Connect with customers anywhere in the world",
                        "Targeted advertising: Reach specific audiences based on demographics, interests, and behaviors",
                        "Measurable results: Track and analyze campaign performance in real-time",
                        "Cost-effective: Lower cost per lead compared to traditional marketing",
                        "Personalization: Deliver customized messages to individual customers",
                        "Increased engagement: Interact directly with customers through social media"
                    }
                },
                new Slide
                {
                    Title = $"Digital Marketing Strategy",
                    BulletPoints = new List<string>
                    {
                        "Define your target audience and create buyer personas",
                        "Set SMART goals (Specific, Measurable, Achievable, Relevant, Time-bound)",
                        "Choose the right channels based on where your audience spends time",
                        "Create valuable content that addresses customer needs",
                        "Implement tracking and analytics to measure performance",
                        "Continuously optimize based on data and insights"
                    }
                },
                new Slide
                {
                    Title = $"SEO and Search Marketing",
                    BulletPoints = new List<string>
                    {
                        "On-page SEO: Optimizing content, meta tags, and URLs",
                        "Off-page SEO: Building backlinks and domain authority",
                        "Technical SEO: Improving site speed, mobile-friendliness, and crawlability",
                        "Keyword research: Finding terms your audience searches for",
                        "Local SEO: Optimizing for location-based searches",
                        "Search engine marketing (SEM): Paid search advertising"
                    }
                },
                new Slide
                {
                    Title = $"Social Media Marketing",
                    BulletPoints = new List<string>
                    {
                        "Facebook: Building communities and running targeted ads",
                        "Instagram: Visual storytelling with photos and videos",
                        "LinkedIn: B2B networking and professional content",
                        "Twitter: Real-time engagement and customer service",
                        "TikTok: Short-form video content for younger audiences",
                        "Pinterest: Visual discovery and inspiration"
                    }
                },
                new Slide
                {
                    Title = $"Content Marketing",
                    BulletPoints = new List<string>
                    {
                        "Blog posts: Educational articles that attract organic traffic",
                        "Videos: Engaging visual content for YouTube and social media",
                        "Infographics: Visual representations of data and information",
                        "Podcasts: Audio content for on-the-go consumption",
                        "E-books and whitepapers: In-depth resources for lead generation",
                        "Case studies: Real-world examples of success"
                    }
                },
                new Slide
                {
                    Title = $"Email Marketing",
                    BulletPoints = new List<string>
                    {
                        "Building an email list through opt-ins and lead magnets",
                        "Welcome sequences: Introducing new subscribers to your brand",
                        "Newsletters: Regular updates with valuable content",
                        "Promotional emails: Announcing sales, products, and offers",
                        "Abandoned cart emails: Recovering lost sales",
                        "Segmentation: Sending targeted messages based on user behavior"
                    }
                },
                new Slide
                {
                    Title = $"Analytics and Measurement",
                    BulletPoints = new List<string>
                    {
                        "Google Analytics: Tracking website traffic and user behavior",
                        "Conversion tracking: Measuring goal completions and sales",
                        "ROI analysis: Calculating return on marketing investment",
                        "A/B testing: Comparing different versions of campaigns",
                        "Customer journey mapping: Understanding the path to purchase",
                        "Attribution modeling: Determining which channels drive conversions"
                    }
                },
                new Slide
                {
                    Title = $"Future of Digital Marketing",
                    BulletPoints = new List<string>
                    {
                        "AI-powered marketing: Automated content creation and personalization",
                        "Voice search optimization: Preparing for voice-activated searches",
                        "Interactive content: Engaging users with quizzes, polls, and AR",
                        "Privacy-first marketing: Adapting to cookie-less future",
                        "Video dominance: Continued growth of video content",
                        "Social commerce: Buying directly through social platforms"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetProjectManagementSlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Project Management",
                    Content = "Project management is the strategic application of knowledge, skills, tools, and techniques to project activities to meet specific requirements. It is a critical discipline that helps organizations deliver high-quality results on time and within budget by effectively coordinating teams, managing resources, and mitigating risks through a structured process.",
                    BulletPoints = new List<string>
                    {
                        "Application of expert knowledge and techniques",
                        "Structured approach to resource coordination",
                        "Focus on scope, quality, and time constraints",
                        "Strategic mitigation of operational risks"
                    }
                },
                new Slide
                {
                    Title = $"Project Life Cycle Phases",
                    BulletPoints = new List<string>
                    {
                        "Initiation: Defining the project at a broad level and obtaining authorization to start",
                        "Planning: Establishing scope, objectives, and course of action",
                        "Execution: Completing the work defined in the project plan",
                        "Monitoring & Controlling: Tracking, reviewing, and regulating progress",
                        "Closure: Formal acceptance and ending of the project"
                    }
                },
                new Slide
                {
                    Title = $"Project Management Methodologies",
                    BulletPoints = new List<string>
                    {
                        "Waterfall: Sequential phases where each phase must be completed before the next",
                        "Agile: Iterative approach with frequent delivery and customer feedback",
                        "Scrum: Framework for Agile with sprints, daily stand-ups, and retrospectives",
                        "Kanban: Visual workflow management with continuous delivery",
                        "PRINCE2: Process-based methodology with defined roles and stages",
                        "Lean: Focus on efficiency and eliminating waste"
                    }
                },
                new Slide
                {
                    Title = $"Key Project Management Knowledge Areas",
                    BulletPoints = new List<string>
                    {
                        "Scope Management: Defining and controlling what is and isn't included",
                        "Schedule Management: Planning and controlling project timeline",
                        "Cost Management: Estimating, budgeting, and controlling costs",
                        "Quality Management: Ensuring project meets quality requirements",
                        "Resource Management: Identifying and managing project resources",
                        "Communications Management: Planning and executing project communications",
                        "Risk Management: Identifying, analyzing, and responding to risks",
                        "Procurement Management: Acquiring goods and services from external sources",
                        "Stakeholder Management: Identifying and engaging project stakeholders"
                    }
                },
                new Slide
                {
                    Title = $"Project Planning Tools",
                    BulletPoints = new List<string>
                    {
                        "Work Breakdown Structure (WBS): Hierarchical decomposition of work",
                        "Gantt Charts: Visual timeline of tasks and dependencies",
                        "Network Diagrams: Showing task relationships and critical path",
                        "Risk Register: Documenting identified risks and response plans",
                        "RACI Matrix: Defining roles and responsibilities",
                        "Budget Estimates: Forecasting project costs"
                    }
                },
                new Slide
                {
                    Title = $"Risk Management in Projects",
                    BulletPoints = new List<string>
                    {
                        "Risk Identification: Finding potential risks that could affect the project",
                        "Risk Analysis: Assessing probability and impact of identified risks",
                        "Risk Response Planning: Developing strategies to address risks",
                        "Risk Monitoring: Tracking identified risks and identifying new ones",
                        "Mitigation Strategies: Actions to reduce probability or impact",
                        "Contingency Plans: Backup plans for when risks occur"
                    }
                },
                new Slide
                {
                    Title = $"Team Leadership in Projects",
                    BulletPoints = new List<string>
                    {
                        "Motivating team members to perform at their best",
                        "Resolving conflicts and building consensus",
                        "Communicating vision and expectations clearly",
                        "Empowering team members with autonomy and trust",
                        "Providing regular feedback and recognition",
                        "Building a collaborative and inclusive team culture"
                    }
                },
                new Slide
                {
                    Title = $"Project Success Factors",
                    BulletPoints = new List<string>
                    {
                        "Clear project objectives and scope",
                        "Strong executive support and sponsorship",
                        "Effective communication with stakeholders",
                        "Skilled and motivated project team",
                        "Realistic planning and resource allocation",
                        "Proactive risk management",
                        "Regular monitoring and timely adjustments"
                    }
                },
                new Slide
                {
                    Title = $"Common Project Challenges",
                    BulletPoints = new List<string>
                    {
                        "Scope creep: Uncontrolled changes in project scope",
                        "Resource constraints: Limited time, budget, or personnel",
                        "Communication issues: Misunderstandings among team members",
                        "Unrealistic expectations from stakeholders",
                        "Technical challenges and unexpected problems",
                        "Team conflicts and low morale"
                    }
                },
                new Slide
                {
                    Title = $"Future of Project Management",
                    BulletPoints = new List<string>
                    {
                        "AI and automation in project management",
                        "Remote and hybrid team management",
                        "Agile at scale for large projects",
                        "Sustainability in project management",
                        "Data-driven decision making",
                        "Emphasis on soft skills and emotional intelligence"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetAISlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Artificial Intelligence",
                    Content = "Artificial Intelligence (AI) represents the simulation of human intelligence processes by machines, especially computer systems. These processes include learning, reasoning, and self-correction, enabling machines to perform complex tasks like natural language processing, visual perception, and decision-making that were previously exclusive to human cognition.",
                    BulletPoints = new List<string>
                    {
                        "Simulation of human cognitive functions",
                        "Machine learning and self-correction capabilities",
                        "Integration of NLP and computer vision",
                        "Automation of complex decision-making processes"
                    }
                },
                new Slide
                {
                    Title = $"Types of AI",
                    BulletPoints = new List<string>
                    {
                        "Narrow AI (Weak AI): Designed to perform specific tasks (e.g., facial recognition)",
                        "General AI (Strong AI): Can understand and learn any intellectual task like humans",
                        "Superintelligence: Hypothetical AI that surpasses human intelligence",
                        "Reactive Machines: Basic AI that responds to current situations without memory",
                        "Limited Memory: AI that can use past experiences to inform decisions",
                        "Theory of Mind: AI that understands emotions and mental states",
                        "Self-aware AI: AI with consciousness and self-awareness"
                    }
                },
                new Slide
                {
                    Title = $"Machine Learning",
                    BulletPoints = new List<string>
                    {
                        "Supervised Learning: Training on labeled data to make predictions",
                        "Unsupervised Learning: Finding patterns in unlabeled data",
                        "Reinforcement Learning: Learning through trial and error with rewards",
                        "Deep Learning: Using neural networks with multiple layers",
                        "Neural Networks: Computing systems inspired by biological neural networks",
                        "Training, validation, and testing: Evaluating model performance"
                    }
                },
                new Slide
                {
                    Title = $"Natural Language Processing",
                    BulletPoints = new List<string>
                    {
                        "NLP enables computers to understand, interpret, and generate human language",
                        "Tokenization: Breaking text into words or phrases",
                        "Sentiment Analysis: Determining emotional tone of text",
                        "Named Entity Recognition: Identifying people, places, organizations",
                        "Machine Translation: Translating between languages",
                        "Text Generation: Creating human-like text",
                        "Speech Recognition: Converting spoken language to text"
                    }
                },
                new Slide
                {
                    Title = $"Computer Vision",
                    BulletPoints = new List<string>
                    {
                        "Computer Vision enables machines to interpret and understand visual information",
                        "Image Classification: Identifying what object is in an image",
                        "Object Detection: Locating and identifying multiple objects",
                        "Image Segmentation: Partitioning images into meaningful regions",
                        "Face Recognition: Identifying individuals by facial features",
                        "Optical Character Recognition (OCR): Converting text in images to machine-readable text",
                        "Video Analysis: Understanding content in video sequences"
                    }
                },
                new Slide
                {
                    Title = $"AI Applications in Business",
                    BulletPoints = new List<string>
                    {
                        "Customer Service: Chatbots and virtual assistants",
                        "Marketing: Personalized recommendations and targeting",
                        "Sales: Lead scoring and sales forecasting",
                        "HR: Resume screening and employee engagement",
                        "Finance: Fraud detection and algorithmic trading",
                        "Operations: Predictive maintenance and supply chain optimization",
                        "Product Development: AI-powered design and testing"
                    }
                },
                new Slide
                {
                    Title = $"Ethical Considerations in AI",
                    BulletPoints = new List<string>
                    {
                        "Bias and Fairness: AI can perpetuate or amplify existing biases",
                        "Privacy: Protecting personal data used in AI systems",
                        "Transparency: Understanding how AI makes decisions",
                        "Accountability: Who is responsible for AI decisions",
                        "Job Displacement: AI's impact on employment",
                        "Safety and Security: Ensuring AI systems are safe from misuse",
                        "Regulation: Legal frameworks for AI governance"
                    }
                },
                new Slide
                {
                    Title = $"AI Tools and Frameworks",
                    BulletPoints = new List<string>
                    {
                        "TensorFlow: Open-source machine learning framework by Google",
                        "PyTorch: Deep learning platform by Facebook",
                        "Scikit-learn: Machine learning library for Python",
                        "Keras: High-level neural networks API",
                        "OpenAI API: Access to GPT models",
                        "Hugging Face: Transformers library for NLP",
                        "Jupyter Notebooks: Interactive development environment"
                    }
                },
                new Slide
                {
                    Title = $"Challenges in AI Development",
                    BulletPoints = new List<string>
                    {
                        "Data Quality: AI requires large amounts of high-quality data",
                        "Computational Resources: Training models requires significant computing power",
                        "Explainability: Understanding complex model decisions",
                        "Integration: Incorporating AI into existing systems",
                        "Talent Gap: Shortage of skilled AI professionals",
                        "Cost: Developing and deploying AI requires significant investment"
                    }
                },
                new Slide
                {
                    Title = $"Future of AI",
                    BulletPoints = new List<string>
                    {
                        "Generative AI: Creating content, images, and code",
                        "Edge AI: Running AI on devices rather than in the cloud",
                        "Explainable AI: Making AI decisions more transparent",
                        "AI Regulation: Government frameworks for AI governance",
                        "Human-AI Collaboration: AI augmenting rather than replacing humans",
                        "General AI: Moving toward systems with broader capabilities"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetCivicYouthSlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Youth Civic Engagement",
                    BulletPoints = new List<string>
                    {
                        "Civic engagement among youth refers to the participation of young people in community and political life",
                        "It includes activities like voting, volunteering, community organizing, and advocacy",
                        "Engaging youth in civic activities builds stronger communities and democratic societies",
                        "Key objectives include developing leadership skills, fostering social responsibility, and creating positive change"
                    }
                },
                new Slide
                {
                    Title = $"Forms of Youth Civic Engagement",
                    BulletPoints = new List<string>
                    {
                        "Voting: Participating in elections at local, state, and national levels",
                        "Volunteering: Contributing time to community organizations and causes",
                        "Community Organizing: Bringing people together to address local issues",
                        "Advocacy: Speaking out on issues that affect young people",
                        "Youth Councils: Advisory groups that give young people a voice in government",
                        "Student Government: Leading and representing student bodies",
                        "Protest and Activism: Demonstrating for social and political change"
                    }
                },
                new Slide
                {
                    Title = $"Benefits of Youth Civic Engagement",
                    BulletPoints = new List<string>
                    {
                        "Stronger communities: Youth engagement builds social connections and trust",
                        "Better decisions: Diverse youth perspectives lead to more inclusive policies",
                        "Skill development: Young people gain leadership, communication, and problem-solving skills",
                        "Democratic health: Engaged youth ensure the future of democratic institutions",
                        "Reduced crime: Involved youth are less likely to engage in risky behaviors",
                        "Economic benefits: Civic engagement correlates with future economic participation",
                        "Personal growth: Increased confidence and sense of purpose"
                    }
                },
                new Slide
                {
                    Title = $"Barriers to Youth Civic Engagement",
                    BulletPoints = new List<string>
                    {
                        "Disengagement: Many youth feel disconnected from traditional politics",
                        "Lack of resources: Limited funding for youth programs",
                        "Adult resistance: Some adults don't take youth input seriously",
                        "Access barriers: Not all youth have equal opportunities to participate",
                        "Digital divide: Unequal access to technology for online engagement",
                        "Burnout: Youth activists can experience exhaustion and stress",
                        "Lack of information: Limited knowledge about how to get involved"
                    }
                },
                new Slide
                {
                    Title = $"Youth-Led Movements",
                    BulletPoints = new List<string>
                    {
                        "Youth climate strikes: Global movement led by young people addressing climate change",
                        "March for Our Lives: Student-led gun control advocacy",
                        "Sunrise Movement: Young activists pushing for climate action",
                        "Black Lives Matter youth activists: Young people fighting for racial justice",
                        "Dreamers: Undocumented youth advocating for immigration reform",
                        "Fridays for Future: School strikes for climate action"
                    }
                },
                new Slide
                {
                    Title = $"Digital Civic Engagement",
                    BulletPoints = new List<string>
                    {
                        "Social media activism: Using platforms like Twitter, Instagram, and TikTok for advocacy",
                        "Online petitions: Gathering support for causes through platforms like Change.org",
                        "Digital organizing: Using technology to coordinate actions and events",
                        "Hashtag activism: Creating and spreading viral campaign hashtags",
                        "Youth-led online communities: Building networks of engaged young people",
                        "Civic tech: Technology tools supporting civic participation"
                    }
                },
                new Slide
                {
                    Title = $"Youth in Government",
                    BulletPoints = new List<string>
                    {
                        "Youth councils: Advising local governments on youth issues",
                        "Student school boards: Giving students voice in education decisions",
                        "Youth mayors and youth parliaments: Simulated government experiences",
                        "Young elected officials: Increasing numbers of young people running for office",
                        "Youth delegates: Young people representing their countries at the UN",
                        "Intergenerational partnerships: Young people working with experienced leaders"
                    }
                },
                new Slide
                {
                    Title = $"Civic Education for Youth",
                    BulletPoints = new List<string>
                    {
                        "Civic knowledge: Understanding government structures, rights, and responsibilities",
                        "Civic skills: Abilities to participate effectively in civic life",
                        "Civic dispositions: Values and attitudes that support democratic participation",
                        "Service learning: Combining community service with classroom instruction",
                        "Mock elections and simulations: Hands-on civic experiences",
                        "Media literacy: Understanding how to evaluate news and information"
                    }
                },
                new Slide
                {
                    Title = $"Best Practices for Youth Engagement",
                    BulletPoints = new List<string>
                    {
                        "Start early: Introduce civic concepts at young ages",
                        "Make it relevant: Connect civic engagement to youth interests",
                        "Provide mentorship: Connect young people with experienced leaders",
                        "Create safe spaces: Ensure environments where youth feel comfortable participating",
                        "Celebrate contributions: Recognize and value youth input",
                        "Build partnerships: Collaborate with schools, community organizations, and government",
                        "Provide resources: Ensure youth have what they need to participate"
                    }
                },
                new Slide
                {
                    Title = $"Future of Youth Civic Engagement",
                    BulletPoints = new List<string>
                    {
                        "Digital civic engagement: Online platforms for youth participation",
                        "Climate activism: Youth-led movements addressing environmental issues",
                        "Youth in government: More young people running for and holding office",
                        "Global youth networks: International connections among young activists",
                        "Civic tech: Technology tools supporting civic participation",
                        "Intergenerational partnerships: Young people working with experienced leaders"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetLeadershipSlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Leadership",
                    Content = "Leadership is the art of motivating and guiding a group of people to act toward achieving a common goal. It involves communicating a compelling vision, building a foundation of trust, and empowering individuals to reach their full potential. A true leader does not just manage tasks but inspires people to innovate and collaborate effectively.",
                    BulletPoints = new List<string>
                    {
                        "Motivating groups toward common objectives",
                        "Communicating vision and building trust",
                        "Empowering individuals for peak performance",
                        "Inspiring innovation and collaborative culture"
                    }
                },
                new Slide
                {
                    Title = $"Leadership Styles",
                    BulletPoints = new List<string>
                    {
                        "Autocratic: Leader makes decisions without input from team members",
                        "Democratic: Leader involves team members in decision-making",
                        "Laissez-faire: Leader provides minimal direction and allows team to make decisions",
                        "Transformational: Leader inspires and motivates team to achieve extraordinary outcomes",
                        "Transactional: Leader focuses on supervision, organization, and performance monitoring",
                        "Servant leadership: Leader prioritizes the needs of team members",
                        "Situational leadership: Leader adapts style based on situation and team readiness"
                    }
                },
                new Slide
                {
                    Title = $"Key Leadership Qualities",
                    BulletPoints = new List<string>
                    {
                        "Vision: Creating and communicating a compelling future direction",
                        "Integrity: Acting with honesty, ethics, and consistency",
                        "Emotional intelligence: Understanding and managing emotions in self and others",
                        "Communication: Clearly conveying ideas and listening to others",
                        "Decision-making: Making timely and informed choices",
                        "Adaptability: Adjusting approach as situations change",
                        "Resilience: Bouncing back from setbacks and challenges"
                    }
                },
                new Slide
                {
                    Title = $"Leading Teams",
                    BulletPoints = new List<string>
                    {
                        "Building trust: Creating psychological safety within the team",
                        "Setting clear expectations: Defining roles, responsibilities, and goals",
                        "Delegating effectively: Assigning tasks based on strengths and development needs",
                        "Providing feedback: Offering regular, constructive input",
                        "Resolving conflicts: Addressing disagreements constructively",
                        "Celebrating successes: Recognizing team and individual achievements"
                    }
                },
                new Slide
                {
                    Title = $"Communication for Leaders",
                    BulletPoints = new List<string>
                    {
                        "Articulating vision: Clearly sharing direction and purpose",
                        "Active listening: Fully concentrating on what others are saying",
                        "Giving feedback: Providing input that helps others grow",
                        "Public speaking: Presenting ideas to groups effectively",
                        "Written communication: Crafting clear emails, memos, and messages",
                        "Non-verbal communication: Using body language and tone effectively"
                    }
                },
                new Slide
                {
                    Title = $"Leading Through Change",
                    BulletPoints = new List<string>
                    {
                        "Creating urgency: Helping others understand why change is needed",
                        "Building coalition: Enlisting support from key stakeholders",
                        "Developing vision: Creating a clear picture of the future state",
                        "Communicating for buy-in: Helping others understand and support change",
                        "Empowering action: Removing barriers to change",
                        "Creating short-term wins: Building momentum with early successes",
                        "Sustaining change: Embedding new approaches into culture"
                    }
                },
                new Slide
                {
                    Title = $"Developing Others",
                    BulletPoints = new List<string>
                    {
                        "Coaching: Helping team members improve performance and develop skills",
                        "Mentoring: Providing guidance and support for career development",
                        "Delegating: Giving others opportunities to grow through new responsibilities",
                        "Providing stretch assignments: Challenging team members to grow",
                        "Creating learning opportunities: Supporting ongoing development",
                        "Building successors: Preparing others for future leadership roles"
                    }
                },
                new Slide
                {
                    Title = $"Ethical Leadership",
                    BulletPoints = new List<string>
                    {
                        "Leading with integrity: Doing the right thing even when no one is watching",
                        "Transparency: Being open and honest in communications",
                        "Fairness: Treating all team members equitably",
                        "Accountability: Taking responsibility for decisions and outcomes",
                        "Respect: Valuing diverse perspectives and treating others with dignity",
                        "Social responsibility: Considering impact on broader community"
                    }
                },
                new Slide
                {
                    Title = $"Challenges in Leadership",
                    BulletPoints = new List<string>
                    {
                        "Resistance to change: Team members may resist new directions",
                        "Decision fatigue: Making too many decisions can reduce quality",
                        "Isolation: Leaders can feel lonely at the top",
                        "Balancing priorities: Managing competing demands and stakeholders",
                        "Imposter syndrome: Feeling inadequate despite success",
                        "Burnout: Managing stress and maintaining well-being"
                    }
                },
                new Slide
                {
                    Title = $"Developing Your Leadership Skills",
                    BulletPoints = new List<string>
                    {
                        "Seek feedback: Ask others how you can improve",
                        "Find mentors: Learn from experienced leaders",
                        "Read widely: Study leadership theories and biographies",
                        "Take on challenges: Step outside your comfort zone",
                        "Reflect regularly: Think about your experiences and lessons learned",
                        "Practice self-care: Maintain physical and mental well-being",
                        "Never stop learning: Continuously develop new skills"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetCommunicationSlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Communication",
                    BulletPoints = new List<string>
                    {
                        "Communication is the process of exchanging information, ideas, and feelings between people",
                        "Effective communication involves clear messaging, active listening, and appropriate channels",
                        "Communication can be verbal, non-verbal, written, or visual",
                        "Good communication builds trust, relationships, and understanding"
                    }
                },
                new Slide
                {
                    Title = $"The Communication Process",
                    BulletPoints = new List<string>
                    {
                        "Sender: The person initiating the message",
                        "Message: The information being conveyed",
                        "Channel: The medium used to send the message",
                        "Receiver: The person for whom the message is intended",
                        "Feedback: The receiver's response to the message",
                        "Noise: Anything that interferes with or distorts the message",
                        "Context: The situation and environment in which communication occurs"
                    }
                },
                new Slide
                {
                    Title = $"Verbal Communication",
                    BulletPoints = new List<string>
                    {
                        "Word choice: Selecting appropriate language for the audience",
                        "Tone of voice: How words are spoken affects meaning",
                        "Pace and volume: Speed and loudness of speech",
                        "Clarity: Being easily understood",
                        "Conciseness: Getting to the point without unnecessary words",
                        "Active listening: Fully concentrating on what is being said"
                    }
                },
                new Slide
                {
                    Title = $"Non-Verbal Communication",
                    BulletPoints = new List<string>
                    {
                        "Body language: Posture, gestures, and movement",
                        "Facial expressions: Showing emotions through the face",
                        "Eye contact: Conveying interest and attention",
                        "Personal space: Distance between communicators",
                        "Touch: Physical contact and its meaning",
                        "Appearance: How we present ourselves visually",
                        "Paralanguage: Voice qualities like pitch, tone, and pace"
                    }
                },
                new Slide
                {
                    Title = $"Written Communication",
                    BulletPoints = new List<string>
                    {
                        "Emails: Professional and clear electronic messages",
                        "Reports: Structured documents presenting information",
                        "Memos: Internal business communications",
                        "Letters: Formal written correspondence",
                        "Proposals: Documents suggesting courses of action",
                        "Social media: Public-facing written content",
                        "Documentation: Records of processes and decisions"
                    }
                },
                new Slide
                {
                    Title = $"Barriers to Effective Communication",
                    BulletPoints = new List<string>
                    {
                        "Language barriers: Different languages or jargon",
                        "Cultural differences: Varying norms and expectations",
                        "Emotional barriers: Strong feelings that impede understanding",
                        "Physical barriers: Distance, noise, or technology issues",
                        "Perceptual barriers: Different interpretations of the same message",
                        "Information overload: Too much information to process",
                        "Lack of feedback: Not confirming understanding"
                    }
                },
                new Slide
                {
                    Title = $"Active Listening Skills",
                    BulletPoints = new List<string>
                    {
                        "Pay attention: Focus completely on the speaker",
                        "Show you're listening: Use body language and small verbal cues",
                        "Provide feedback: Ask questions and paraphrase",
                        "Defer judgment: Don't interrupt or rush to conclusions",
                        "Respond appropriately: Be respectful and thoughtful",
                        "Empathize: Try to understand the speaker's perspective"
                    }
                },
                new Slide
                {
                    Title = $"Communication in the Digital Age",
                    BulletPoints = new List<string>
                    {
                        "Email etiquette: Professional and clear electronic communication",
                        "Video conferencing: Effective virtual meetings",
                        "Instant messaging: Quick, informal team communication",
                        "Social media: Public-facing communication",
                        "Digital body language: Tone and style in written messages",
                        "Remote collaboration: Communicating across distances",
                        "Managing digital distractions: Staying focused despite notifications"
                    }
                },
                new Slide
                {
                    Title = $"Conflict Resolution Communication",
                    BulletPoints = new List<string>
                    {
                        "Stay calm: Manage emotions during difficult conversations",
                        "Listen actively: Understand the other person's perspective",
                        "Use 'I' statements: Express your own feelings without blame",
                        "Focus on interests: Address underlying needs, not positions",
                        "Find common ground: Identify shared goals",
                        "Brainstorm solutions: Work together to find options",
                        "Agree on action: Commit to specific next steps"
                    }
                },
                new Slide
                {
                    Title = $"Improving Your Communication Skills",
                    BulletPoints = new List<string>
                    {
                        "Practice active listening: Focus on understanding others",
                        "Seek feedback: Ask others how you can improve",
                        "Observe good communicators: Learn from examples",
                        "Join speaking groups: Organizations like Toastmasters",
                        "Write regularly: Practice clear written communication",
                        "Record yourself: Review and improve your speaking",
                        "Be mindful of non-verbal cues: Pay attention to body language"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetEntrepreneurshipSlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Entrepreneurship",
                    BulletPoints = new List<string>
                    {
                        "Entrepreneurship is the process of starting, organizing, and managing a new business venture",
                        "Entrepreneurs identify opportunities, take risks, and innovate to create value",
                        "Successful entrepreneurs combine vision, resilience, and business acumen",
                        "Entrepreneurship drives innovation, job creation, and economic growth"
                    }
                },
                new Slide
                {
                    Title = $"Types of Entrepreneurs",
                    BulletPoints = new List<string>
                    {
                        "Small business entrepreneurs: Local shops, restaurants, and service providers",
                        "Scalable startup entrepreneurs: High-growth ventures seeking investment",
                        "Social entrepreneurs: Ventures with social or environmental missions",
                        "Corporate entrepreneurs: Innovators within existing organizations",
                        "Serial entrepreneurs: Continuously starting new ventures",
                        "Lifestyle entrepreneurs: Building businesses around personal interests"
                    }
                },
                new Slide
                {
                    Title = $"The Entrepreneurial Mindset",
                    BulletPoints = new List<string>
                    {
                        "Opportunity recognition: Identifying market gaps and customer needs",
                        "Risk tolerance: Comfort with uncertainty and potential failure",
                        "Resilience: Bouncing back from setbacks and challenges",
                        "Adaptability: Pivoting when circumstances change",
                        "Passion: Deep commitment to the venture",
                        "Self-efficacy: Belief in ability to succeed",
                        "Continuous learning: Always seeking new knowledge"
                    }
                },
                new Slide
                {
                    Title = $"Finding Business Ideas",
                    BulletPoints = new List<string>
                    {
                        "Identify problems: Look for pain points people need solved",
                        "Follow your passion: Turn interests into business opportunities",
                        "Leverage your skills: Use your expertise to create value",
                        "Observe trends: Capitalize on emerging market shifts",
                        "Improve existing products: Find ways to make things better",
                        "Copy success: Adapt proven models to new markets",
                        "Talk to customers: Understand their needs and frustrations"
                    }
                },
                new Slide
                {
                    Title = $"Validating Your Business Idea",
                    BulletPoints = new List<string>
                    {
                        "Customer interviews: Talk to potential customers about their needs",
                        "Surveys: Gather data from larger groups",
                        "Minimum Viable Product (MVP): Create a simple version to test",
                        "Landing pages: Gauge interest before building",
                        "Pre-sales: Get customers to commit before launch",
                        "Competitor analysis: Understand the competitive landscape",
                        "Market sizing: Estimate total addressable market"
                    }
                },
                new Slide
                {
                    Title = $"Business Planning",
                    BulletPoints = new List<string>
                    {
                        "Executive summary: Overview of the business opportunity",
                        "Company description: Mission, vision, and values",
                        "Market analysis: Understanding customers and competition",
                        "Product or service: What you're offering",
                        "Marketing and sales strategy: How you'll reach customers",
                        "Management team: Who's leading the venture",
                        "Financial projections: Revenue, expenses, and funding needs"
                    }
                },
                new Slide
                {
                    Title = $"Funding Your Startup",
                    BulletPoints = new List<string>
                    {
                        "Bootstrapping: Using personal savings and revenue",
                        "Friends and family: Raising from people you know",
                        "Angel investors: Individuals investing their own money",
                        "Venture capital: Professional investors funding high-growth startups",
                        "Crowdfunding: Raising small amounts from many people",
                        "Bank loans: Traditional debt financing",
                        "Grants: Non-dilutive funding from governments and foundations"
                    }
                },
                new Slide
                {
                    Title = $"Marketing for Startups",
                    BulletPoints = new List<string>
                    {
                        "Digital marketing: SEO, content, and social media",
                        "Content marketing: Creating valuable content to attract customers",
                        "Social media marketing: Building community and engagement",
                        "Email marketing: Nurturing leads and customers",
                        "Partnerships: Collaborating with other businesses",
                        "PR and media coverage: Getting featured in publications",
                        "Referral programs: Encouraging customers to refer others"
                    }
                },
                new Slide
                {
                    Title = $"Common Startup Challenges",
                    BulletPoints = new List<string>
                    {
                        "Cash flow management: Balancing income and expenses",
                        "Customer acquisition: Finding and retaining first customers",
                        "Hiring: Finding and keeping talented employees",
                        "Competition: Standing out in crowded markets",
                        "Scaling: Growing without breaking what works",
                        "Time management: Balancing competing priorities",
                        "Burnout: Managing stress and maintaining well-being"
                    }
                },
                new Slide
                {
                    Title = $"Keys to Entrepreneurial Success",
                    BulletPoints = new List<string>
                    {
                        "Solve a real problem: Address genuine customer needs",
                        "Build a strong team: Surround yourself with talented people",
                        "Listen to customers: Continuously gather and act on feedback",
                        "Stay lean: Minimize costs and maximize efficiency",
                        "Be adaptable: Pivot when necessary",
                        "Network actively: Build relationships with mentors and peers",
                        "Persevere: Keep going through challenges and setbacks"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetPsychologySlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Psychology",
                    BulletPoints = new List<string>
                    {
                        "Psychology is the scientific study of the mind and behavior",
                        "It explores thoughts, emotions, motivations, and actions of individuals and groups",
                        "Psychology encompasses clinical, cognitive, developmental, and social branches",
                        "Understanding psychology helps us understand ourselves and others better"
                    }
                },
                new Slide
                {
                    Title = $"Major Branches of Psychology",
                    BulletPoints = new List<string>
                    {
                        "Clinical psychology: Assessment and treatment of mental health issues",
                        "Cognitive psychology: Study of mental processes like thinking and memory",
                        "Developmental psychology: Study of how people grow and change over time",
                        "Social psychology: Study of how people interact and influence each other",
                        "Behavioral psychology: Study of observable behavior and conditioning",
                        "Neuropsychology: Study of brain-behavior relationships",
                        "Industrial-organizational psychology: Psychology in workplace settings"
                    }
                },
                new Slide
                {
                    Title = $"Cognitive Psychology",
                    BulletPoints = new List<string>
                    {
                        "Memory: How information is encoded, stored, and retrieved",
                        "Attention: How we focus on certain stimuli while ignoring others",
                        "Perception: How we interpret sensory information",
                        "Learning: How we acquire new knowledge and skills",
                        "Language: How we understand and produce communication",
                        "Problem-solving: How we find solutions to challenges",
                        "Decision-making: How we make choices"
                    }
                },
                new Slide
                {
                    Title = $"Developmental Psychology",
                    BulletPoints = new List<string>
                    {
                        "Prenatal development: Growth before birth",
                        "Infancy and childhood: Early cognitive and social development",
                        "Adolescence: Identity formation and peer relationships",
                        "Adulthood: Career, relationships, and family",
                        "Aging: Cognitive changes in later life",
                        "Piaget's stages: Cognitive development theory",
                        "Erikson's stages: Psychosocial development across lifespan"
                    }
                },
                new Slide
                {
                    Title = $"Social Psychology",
                    BulletPoints = new List<string>
                    {
                        "Attribution: How we explain others' behavior",
                        "Conformity: Changing behavior to match group norms",
                        "Obedience: Following authority figures",
                        "Group dynamics: How groups influence individual behavior",
                        "Prejudice and discrimination: Attitudes toward groups",
                        "Attraction and relationships: Why we form connections",
                        "Prosocial behavior: Helping and altruism"
                    }
                },
                new Slide
                {
                    Title = $"Mental Health Conditions",
                    BulletPoints = new List<string>
                    {
                        "Anxiety disorders: Excessive fear and worry",
                        "Depression: Persistent sadness and loss of interest",
                        "Bipolar disorder: Extreme mood swings",
                        "PTSD: Trauma-related psychological effects",
                        "OCD: Unwanted thoughts and repetitive behaviors",
                        "Eating disorders: Disrupted eating patterns",
                        "Personality disorders: Long-term patterns of behavior"
                    }
                },
                new Slide
                {
                    Title = $"Therapeutic Approaches",
                    BulletPoints = new List<string>
                    {
                        "Cognitive-behavioral therapy (CBT): Changing thoughts and behaviors",
                        "Psychoanalysis: Exploring unconscious conflicts",
                        "Humanistic therapy: Focusing on personal growth",
                        "Dialectical behavior therapy (DBT): Managing emotions",
                        "Family therapy: Working with relationship systems",
                        "Group therapy: Healing in community settings",
                        "Medication: Psychopharmacological treatments"
                    }
                },
                new Slide
                {
                    Title = $"Research Methods in Psychology",
                    BulletPoints = new List<string>
                    {
                        "Experiments: Manipulating variables to test cause and effect",
                        "Correlational studies: Examining relationships between variables",
                        "Observational studies: Watching behavior in natural settings",
                        "Case studies: In-depth examination of individuals",
                        "Surveys: Gathering self-reported data",
                        "Longitudinal studies: Tracking people over time",
                        "Cross-sectional studies: Comparing different age groups"
                    }
                },
                new Slide
                {
                    Title = $"Famous Psychology Experiments",
                    BulletPoints = new List<string>
                    {
                        "Stanford prison experiment: Situational influences on behavior",
                        "Milgram obedience studies: Authority and compliance",
                        "Pavlov's dogs: Classical conditioning",
                        "Skinner's operant conditioning: Behavior reinforcement",
                        "Asch conformity experiments: Peer pressure and conformity",
                        "Zimbardo's prison study: Role-playing and dehumanization",
                        "Harlow's monkeys: Attachment and comfort"
                    }
                },
                new Slide
                {
                    Title = $"Applying Psychology in Daily Life",
                    BulletPoints = new List<string>
                    {
                        "Self-awareness: Understanding your own thoughts and feelings",
                        "Relationship skills: Improving communication and connection",
                        "Stress management: Coping with life's challenges",
                        "Parenting: Understanding child development",
                        "Workplace effectiveness: Motivating and collaborating with others",
                        "Learning strategies: Studying more effectively",
                        "Personal growth: Developing healthier habits"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetSustainabilitySlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Sustainability",
                    BulletPoints = new List<string>
                    {
                        "Sustainability refers to meeting present needs without compromising future generations",
                        "It encompasses environmental, social, and economic dimensions (triple bottom line)",
                        "Sustainable practices reduce waste, conserve resources, and promote equity",
                        "Sustainability is essential for long-term human and planetary health"
                    }
                },
                new Slide
                {
                    Title = $"The Three Pillars of Sustainability",
                    BulletPoints = new List<string>
                    {
                        "Environmental sustainability: Protecting natural resources and ecosystems",
                        "Social sustainability: Ensuring equity, justice, and community well-being",
                        "Economic sustainability: Maintaining viable businesses and economies",
                        "The triple bottom line: People, planet, profit",
                        "Interconnectedness: How the three pillars depend on each other",
                        "Trade-offs: Balancing competing sustainability goals"
                    }
                },
                new Slide
                {
                    Title = $"Environmental Sustainability",
                    BulletPoints = new List<string>
                    {
                        "Climate change: Reducing greenhouse gas emissions",
                        "Biodiversity conservation: Protecting species and ecosystems",
                        "Resource management: Using water, forests, and minerals sustainably",
                        "Pollution reduction: Minimizing air, water, and land contamination",
                        "Waste management: Reducing, reusing, and recycling",
                        "Renewable energy: Solar, wind, hydro, and geothermal power",
                        "Circular economy: Eliminating waste through reuse and recycling"
                    }
                },
                new Slide
                {
                    Title = $"Social Sustainability",
                    BulletPoints = new List<string>
                    {
                        "Equity and justice: Fair treatment of all people",
                        "Human rights: Protecting fundamental freedoms",
                        "Community development: Building strong, resilient communities",
                        "Education and awareness: Empowering people with knowledge",
                        "Health and well-being: Ensuring access to healthcare",
                        "Cultural preservation: Protecting diverse traditions",
                        "Labor rights: Fair wages and working conditions"
                    }
                },
                new Slide
                {
                    Title = $"Economic Sustainability",
                    BulletPoints = new List<string>
                    {
                        "Long-term viability: Businesses that last",
                        "Fair distribution: Sharing economic benefits broadly",
                        "Innovation: Creating sustainable products and services",
                        "Resource efficiency: Doing more with less",
                        "Green jobs: Employment in sustainable industries",
                        "Sustainable consumption: Buying responsibly",
                        "Circular business models: Designing out waste"
                    }
                },
                new Slide
                {
                    Title = $"Corporate Sustainability",
                    BulletPoints = new List<string>
                    {
                        "ESG criteria: Environmental, Social, and Governance factors",
                        "Sustainability reporting: Disclosing environmental and social impact",
                        "Carbon footprint: Measuring and reducing emissions",
                        "Supply chain sustainability: Ensuring responsible sourcing",
                        "B Corp certification: Meeting high social and environmental standards",
                        "Green marketing: Communicating sustainability efforts",
                        "Stakeholder engagement: Involving all affected parties"
                    }
                },
                new Slide
                {
                    Title = $"Sustainable Development Goals (SDGs)",
                    BulletPoints = new List<string>
                    {
                        "No poverty: Ending poverty in all forms",
                        "Zero hunger: Achieving food security",
                        "Good health and well-being: Ensuring healthy lives",
                        "Quality education: Inclusive and equitable education",
                        "Gender equality: Empowering women and girls",
                        "Clean water and sanitation: Access for all",
                        "Affordable and clean energy: Sustainable energy for everyone",
                        "Decent work and economic growth: Productive employment",
                        "Industry, innovation, infrastructure: Sustainable industrialization",
                        "Reduced inequalities: Addressing disparities"
                    }
                },
                new Slide
                {
                    Title = $"Individual Actions for Sustainability",
                    BulletPoints = new List<string>
                    {
                        "Reduce consumption: Buy less, choose wisely",
                        "Conserve energy: Turn off lights, use efficient appliances",
                        "Save water: Fix leaks, take shorter showers",
                        "Minimize waste: Reuse items, recycle properly",
                        "Choose sustainable transport: Walk, bike, use transit",
                        "Eat sustainably: Reduce meat, choose local food",
                        "Support sustainable brands: Vote with your wallet",
                        "Get involved: Volunteer, advocate, educate others"
                    }
                },
                new Slide
                {
                    Title = $"Challenges to Sustainability",
                    BulletPoints = new List<string>
                    {
                        "Short-term thinking: Prioritizing immediate gains over long-term health",
                        "Economic pressures: Cost concerns can discourage sustainable choices",
                        "Political barriers: Lack of supportive policies and regulations",
                        "Behavioral change: People resist changing habits",
                        "Technological limitations: Some solutions aren't ready yet",
                        "Global coordination: Problems require international cooperation",
                        "Measurement difficulties: Some impacts are hard to quantify"
                    }
                },
                new Slide
                {
                    Title = $"The Future of Sustainability",
                    BulletPoints = new List<string>
                    {
                        "Circular economy: Eliminating waste through reuse and recycling",
                        "Net-zero commitments: Companies aiming for carbon neutrality",
                        "Nature-based solutions: Using ecosystems to address challenges",
                        "Sustainable finance: Investment focused on environmental impact",
                        "Regenerative practices: Going beyond sustainability to restore systems",
                        "Climate tech: Innovation addressing climate change",
                        "Youth activism: Young people driving change"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetMarketingSlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Marketing",
                    BulletPoints = new List<string>
                    {
                        "Marketing is the process of creating, communicating, and delivering value to customers",
                        "It involves understanding customer needs and developing products to meet them",
                        "Marketing builds brands, drives sales, and creates customer relationships",
                        "Effective marketing combines strategy, creativity, and analytics"
                    }
                },
                new Slide
                {
                    Title = $"The 4 Ps of Marketing",
                    BulletPoints = new List<string>
                    {
                        "Product: What you're offering to customers",
                        "Price: How much customers pay",
                        "Place: Where and how products are distributed",
                        "Promotion: How you communicate with customers",
                        "These elements work together to create a cohesive marketing strategy"
                    }
                },
                new Slide
                {
                    Title = $"Market Research",
                    BulletPoints = new List<string>
                    {
                        "Primary research: Gathering new data through surveys, interviews, and focus groups",
                        "Secondary research: Analyzing existing data and reports",
                        "Customer segmentation: Dividing markets into distinct groups",
                        "Competitor analysis: Understanding competitive landscape",
                        "SWOT analysis: Strengths, Weaknesses, Opportunities, Threats",
                        "Market sizing: Estimating total addressable market"
                    }
                },
                new Slide
                {
                    Title = $"Brand Building",
                    BulletPoints = new List<string>
                    {
                        "Brand identity: Visual elements like logo, colors, and design",
                        "Brand voice: Personality and tone in communications",
                        "Brand positioning: How you're different from competitors",
                        "Brand awareness: How well customers recognize your brand",
                        "Brand loyalty: Customer commitment to your brand",
                        "Brand equity: The value your brand adds to products"
                    }
                },
                new Slide
                {
                    Title = $"Customer Journey",
                    BulletPoints = new List<string>
                    {
                        "Awareness: Customer becomes aware of your brand",
                        "Consideration: Customer evaluates your offering",
                        "Decision: Customer chooses to purchase",
                        "Purchase: Customer buys your product",
                        "Retention: Customer continues to buy",
                        "Advocacy: Customer recommends your brand to others"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetFinanceSlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Finance",
                    BulletPoints = new List<string>
                    {
                        "Finance is the management of money and assets",
                        "It includes activities like investing, borrowing, lending, and budgeting",
                        "Finance helps individuals and organizations achieve their goals",
                        "Key areas include personal finance, corporate finance, and investments"
                    }
                },
                new Slide
                {
                    Title = $"Personal Finance",
                    BulletPoints = new List<string>
                    {
                        "Budgeting: Planning income and expenses",
                        "Saving: Setting aside money for future needs",
                        "Investing: Growing money through assets",
                        "Debt management: Handling loans and credit",
                        "Retirement planning: Preparing for later years",
                        "Insurance: Protecting against financial risks"
                    }
                },
                new Slide
                {
                    Title = $"Corporate Finance",
                    BulletPoints = new List<string>
                    {
                        "Capital budgeting: Evaluating investment opportunities",
                        "Capital structure: Mix of debt and equity financing",
                        "Working capital management: Managing short-term assets and liabilities",
                        "Financial statements: Balance sheets, income statements, cash flow",
                        "Valuation: Determining company worth",
                        "Mergers and acquisitions: Combining with other companies"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetHealthcareSlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Healthcare",
                    BulletPoints = new List<string>
                    {
                        "Healthcare involves the prevention, diagnosis, and treatment of illness",
                        "It includes medical services, public health, and health policy",
                        "Healthcare systems vary across countries",
                        "Quality healthcare improves quality of life and life expectancy"
                    }
                },
                new Slide
                {
                    Title = $"Healthcare Providers",
                    BulletPoints = new List<string>
                    {
                        "Primary care: First point of contact for patients",
                        "Specialists: Doctors focused on specific conditions",
                        "Hospitals: Facilities for advanced care",
                        "Nurses: Essential caregivers in all settings",
                        "Allied health: Therapists, technicians, and other professionals",
                        "Pharmacists: Medication experts"
                    }
                }
            };

            return slides.Take(Math.Min(slideCount, slides.Count)).ToList();
        }

        private List<Slide> GetEducationSlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Education",
                    BulletPoints = new List<string>
                    {
                        "Education is the process of facilitating learning and acquiring knowledge",
                        "It occurs in formal settings like schools and informal settings like homes",
                        "Education develops skills, knowledge, and character",
                        "It's essential for personal growth and societal progress"
                    }
                },
                new Slide
                {
                    Title = $"Levels of Education",
                    BulletPoints = new List<string>
                    {
                        "Early childhood education: Preschool and kindergarten",
                        "Primary education: Elementary school",
                        "Secondary education: Middle and high school",
                        "Higher education: College and university",
                        "Vocational education: Career and technical training",
                        "Adult education: Lifelong learning"
                    }
                }
            };

            return slides;
        }

        private List<Slide> GetTechnologySlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to Technology",
                    BulletPoints = new List<string>
                    {
                        "Technology refers to tools, systems, and methods created by humans",
                        "It solves problems and makes tasks easier or more efficient",
                        "Technology evolves rapidly and transforms how we live and work",
                        "Key areas include information technology, biotechnology, and engineering"
                    }
                },
                new Slide
                {
                    Title = $"Information Technology",
                    BulletPoints = new List<string>
                    {
                        "Hardware: Physical devices like computers and servers",
                        "Software: Programs and applications",
                        "Networks: Connecting devices and sharing data",
                        "Cloud computing: Accessing resources over the internet",
                        "Cybersecurity: Protecting systems from threats",
                        "Data management: Storing and organizing information"
                    }
                }
            };

            return slides;
        }

        private List<Slide> GetGenericSlides(string topic, int slideCount)
        {
            var slides = new List<Slide>
            {
                new Slide
                {
                    Title = $"Introduction to {topic}",
                    Content = $"{topic} is a significant area of study and application that has gained immense importance in the modern world. This presentation provides a comprehensive overview of its fundamental principles, current state, and strategic impact, helping you understand how it influences various sectors and why it remains a critical topic for professionals and students alike.",
                    BulletPoints = new List<string>
                    {
                        $"Comprehensive introduction to {topic}",
                        $"Analysis of its importance in today's world",
                        $"Strategic objectives for mastering {topic}",
                        $"Core learning outcomes for this session"
                    }
                },
                new Slide
                {
                    Title = $"Core Concepts of {topic}",
                    Content = $"Understanding the foundation of {topic} requires a deep dive into its defining characteristics and operational scope. By examining how this field has evolved over time and identifying the key principles that drive its current methodologies, we can better appreciate its modern relevance and the specific value it brings to both academic research and practical application.",
                    BulletPoints = new List<string>
                    {
                        $"Definition and scope of {topic}",
                        $"Historical evolution and key milestones",
                        $"Fundamental principles and frameworks",
                        $"Modern relevance and industry value"
                    }
                },
                new Slide
                {
                    Title = $"Benefits of {topic}",
                    BulletPoints = new List<string>
                    {
                        $"Improved understanding: How {topic} helps you see things clearly",
                        $"Practical applications: Ways {topic} can be used in real life",
                        $"Personal growth: How learning {topic} develops your skills",
                        $"Professional advantages: Career benefits of knowing {topic}"
                    }
                },
                new Slide
                {
                    Title = $"Applications of {topic}",
                    BulletPoints = new List<string>
                    {
                        $"Industry applications: How different sectors use {topic}",
                        $"Business use cases: Practical examples of {topic} in organizations",
                        $"Educational settings: How {topic} is taught and learned",
                        $"Research opportunities: Current research directions in {topic}"
                    }
                },
                new Slide
                {
                    Title = $"Best Practices for {topic}",
                    BulletPoints = new List<string>
                    {
                        $"Planning: Strategic approach to {topic}",
                        $"Implementation: Step-by-step guidelines for {topic}",
                        $"Monitoring: Tracking progress and results in {topic}",
                        $"Optimization: Continuous improvement strategies for {topic}"
                    }
                },
                new Slide
                {
                    Title = $"Challenges in {topic}",
                    BulletPoints = new List<string>
                    {
                        $"Common obstacle 1: Description and impact on {topic}",
                        $"Common obstacle 2: Description and impact on {topic}",
                        $"Common obstacle 3: Description and impact on {topic}",
                        $"Solutions: How to overcome challenges in {topic}"
                    }
                },
                new Slide
                {
                    Title = $"Future of {topic}",
                    BulletPoints = new List<string>
                    {
                        $"Emerging trend 1: What's coming in {topic}",
                        $"Emerging trend 2: Innovations on the horizon for {topic}",
                        $"Predictions: Expert forecasts for {topic}",
                        $"Preparation: How to get ready for changes in {topic}"
                    }
                },
                new Slide
                {
                    Title = $"Case Studies: {topic} in Action",
                    BulletPoints = new List<string>
                    {
                        $"Case 1: Organization achieving success with {topic}",
                        $"Case 2: Innovative application of {topic}",
                        $"Key takeaways: Lessons from these examples",
                        $"Apply learnings: How to implement similar strategies"
                    }
                },
                new Slide
                {
                    Title = $"Tools & Resources for {topic}",
                    BulletPoints = new List<string>
                    {
                        $"Essential tool 1: Purpose and benefits for {topic}",
                        $"Essential tool 2: Purpose and benefits for {topic}",
                        $"Learning resources: Books, courses, websites about {topic}",
                        $"Communities: Forums, groups, events for {topic} enthusiasts"
                    }
                },
                new Slide
                {
                    Title = $"Conclusion",
                    BulletPoints = new List<string>
                    {
                        $"Key takeaways about {topic} to remember",
                        $"Next steps for exploring {topic} further",
                        $"Call to action: How you can apply {topic}",
                        $"Q&A: Questions and discussion about {topic}"
                    }
                }
            };

            return slides;
        }
    }
}
