import { Link } from 'react-router-dom';
import './EventPage.css';

const Workshops = () => {
    return (
        <div className="event-page">
            <Link to="/" className="back-button">← Back to Home</Link>
            <div className="event-hero" style={{ backgroundImage: 'url(https://images.unsplash.com/photo-1531482615713-2afd69097998?w=1200&q=80)' }}>
                <div className="event-hero-overlay"></div>
                <div className="event-hero-content">
                    <h1 className="event-page-title">Industry-run Workshops</h1>
                    <p className="event-page-subtitle">Hands-on learning sessions with industry leaders</p>
                </div>
            </div>
            <div className="event-details">
                <section className="event-section">
                    <h2>About the Event</h2>
                    <p>Learn from the best in the industry! Our workshops are conducted by experienced professionals from leading tech companies. Gain practical knowledge, industry insights, and hands-on experience with cutting-edge technologies.</p>
                </section>
                <section className="event-section">
                    <h2>Event Details</h2>
                    <ul>
                        <li><strong>Duration:</strong> 2-3 hours per workshop</li>
                        <li><strong>Capacity:</strong> 50-100 participants per session</li>
                        <li><strong>Format:</strong> Interactive & Hands-on</li>
                        <li><strong>Certificate:</strong> Provided upon completion</li>
                    </ul>
                </section>
                <section className="event-section">
                    <h2>Workshop Topics</h2>
                    <ul>
                        <li>Cloud Computing with AWS/Azure</li>
                        <li>Full Stack Web Development</li>
                        <li>Machine Learning Fundamentals</li>
                        <li>DevOps & CI/CD Pipelines</li>
                        <li>Mobile App Development</li>
                        <li>Cybersecurity Best Practices</li>
                    </ul>
                </section>
                <section className="event-section">
                    <h2>What You'll Get</h2>
                    <ul>
                        <li>Hands-on practical experience</li>
                        <li>Industry expert guidance</li>
                        <li>Workshop materials and resources</li>
                        <li>Networking opportunities</li>
                        <li>Certificate of participation</li>
                    </ul>
                </section>
                <button className="register-event-btn">Register Now</button>
            </div>
        </div>
    );
};

export default Workshops;
