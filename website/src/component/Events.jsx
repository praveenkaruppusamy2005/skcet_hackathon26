import { Link } from 'react-router-dom';
import "./Events.css";

const Events = () => {
    const events = [
        {
            title: "Paper Presentations",
            description: "Showcase your research and technical papers to a panel of experts.",
            id: "paper-presentation",
            size: "large",
            image: "https://images.unsplash.com/photo-1523961131990-5ea7c61b2107?w=800&q=80",
            link: "/events/paper-presentation"
        },
        {
            title: "Project Presentations",
            description: "Display your innovative hardware and software projects.",
            id: "project-presentation",
            size: "large",
            image: "https://images.unsplash.com/photo-1485827404703-89b55fcc595e?w=800&q=80",
            link: "/events/project-presentation"
        },
        {
            title: "HACKVERSE",
            description: "Immersive coding challenges and technical adventures.",
            id: "hackverse",
            size: "small",
            image: "https://images.unsplash.com/photo-1504639725590-34d0984388bd?w=800&q=80",
            link: "/events/hackverse"
        },
        {
            title: "Industry-run Workshops",
            description: "Hands-on learning sessions with industry leaders.",
            id: "workshops",
            size: "small",
            image: "https://images.unsplash.com/photo-1522071820081-009f0129c71c?w=800&q=80",
            link: "/events/workshops"
        }
    ];

    return (
        <div className="events-container">
            <div className="events-header">
                <span className="events-label">EVENTS</span>
                <h2 className="events-main-title">
                    Explore what <span className="events-highlight">HACKATHON'26</span>
                    <br />
                    has to offer...
                </h2>
            </div>
            <div className="events-bento-grid">
                {events.map((event, index) => (
                    <Link key={index} to={event.link} className={`event-card ${event.id} ${event.size}`}>
                        <div className="event-image-bg" style={{ backgroundImage: `url(${event.image})` }}></div>
                        <div className="event-glass-overlay"></div>
                        <div className="event-content">
                            <h3 className="event-card-title">{event.title}</h3>
                            <p className="event-card-description">{event.description}</p>
                        </div>
                    </Link>
                ))}
            </div>
        </div>
    );
};

export default Events;
