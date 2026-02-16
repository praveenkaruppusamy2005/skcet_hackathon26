import { Link } from 'react-router-dom';
import './EventPage.css';

const ProjectPresentation = () => {
    return (
        <div className="event-page">
            <Link to="/" className="back-button">← Back to Home</Link>
            <div className="event-hero" style={{ backgroundImage: 'url(https://images.unsplash.com/photo-1518770660439-4636190af475?w=1200&q=80)' }}>
                <div className="event-hero-overlay"></div>
                <div className="event-hero-content">
                    <h1 className="event-page-title">Project Presentations</h1>
                    <p className="event-page-subtitle">Display your innovative hardware and software projects</p>
                </div>
            </div>
            <div className="event-details">
                <section className="event-section">
                    <h2>About the Event</h2>
                    <p>Showcase your innovative hardware and software projects to industry experts, judges, and fellow participants. Demonstrate your technical skills, creativity, and problem-solving abilities through working prototypes and implementations.</p>
                </section>
                <section className="event-section">
                    <h2>Event Details</h2>
                    <ul>
                        <li><strong>Duration:</strong> Full Day Event</li>
                        <li><strong>Team Size:</strong> 2-4 members</li>
                        <li><strong>Demo Time:</strong> 15-20 minutes</li>
                        <li><strong>Setup Time:</strong> 10 minutes</li>
                    </ul>
                </section>
                <section className="event-section">
                    <h2>Project Categories</h2>
                    <ul>
                        <li>Web & Mobile Applications</li>
                        <li>IoT & Embedded Systems</li>
                        <li>Robotics & Automation</li>
                        <li>AI/ML Applications</li>
                        <li>AR/VR Projects</li>
                        <li>Open Innovation</li>
                    </ul>
                </section>
                <section className="event-section">
                    <h2>Rules & Guidelines</h2>
                    <ul>
                        <li>Working prototype/demo required</li>
                        <li>Bring your own equipment and setup</li>
                        <li>Project documentation mandatory</li>
                        <li>Source code should be available for review</li>
                    </ul>
                </section>
                <button className="register-event-btn">Register Now</button>
            </div>
        </div>
    );
};

export default ProjectPresentation;
