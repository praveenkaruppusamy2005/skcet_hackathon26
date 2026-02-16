import { Link } from 'react-router-dom';
import './EventPage.css';

const PaperPresentation = () => {
    return (
        <div className="event-page">
            <Link to="/" className="back-button">← Back to Home</Link>
            <div className="event-hero" style={{ backgroundImage: 'url(https://images.unsplash.com/photo-1524178232363-1fb2b075b655?w=1200&q=80)' }}>
                <div className="event-hero-overlay"></div>
                <div className="event-hero-content">
                    <h1 className="event-page-title">Paper Presentations</h1>
                    <p className="event-page-subtitle">Showcase your research and technical papers to a panel of experts</p>
                </div>
            </div>
            <div className="event-details">
                <section className="event-section">
                    <h2>About the Event</h2>
                    <p>Present your innovative research, technical findings, and academic work to a distinguished panel of experts and peers. This is your opportunity to share groundbreaking ideas and contribute to the academic community.</p>
                </section>
                <section className="event-section">
                    <h2>Event Details</h2>
                    <ul>
                        <li><strong>Duration:</strong> Full Day Event</li>
                        <li><strong>Team Size:</strong> Individual or Team (Max 3 members)</li>
                        <li><strong>Presentation Time:</strong> 10-15 minutes</li>
                        <li><strong>Q&A Session:</strong> 5 minutes</li>
                    </ul>
                </section>
                <section className="event-section">
                    <h2>Topics</h2>
                    <ul>
                        <li>Artificial Intelligence & Machine Learning</li>
                        <li>Internet of Things (IoT)</li>
                        <li>Cybersecurity</li>
                        <li>Cloud Computing</li>
                        <li>Data Science & Analytics</li>
                        <li>Blockchain Technology</li>
                    </ul>
                </section>
                <section className="event-section">
                    <h2>Rules & Guidelines</h2>
                    <ul>
                        <li>Original research work only</li>
                        <li>PowerPoint or PDF presentation format</li>
                        <li>Proper citation and references required</li>
                        <li>Professional attire mandatory</li>
                    </ul>
                </section>
                <button className="register-event-btn">Register Now</button>
            </div>
        </div>
    );
};

export default PaperPresentation;
