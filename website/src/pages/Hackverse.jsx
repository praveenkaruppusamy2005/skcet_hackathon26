import { Link } from 'react-router-dom';
import './EventPage.css';

const Hackverse = () => {
    return (
        <div className="event-page">
            <Link to="/" className="back-button">← Back to Home</Link>
            <div className="event-hero" style={{ backgroundImage: 'url(https://images.unsplash.com/photo-1461749280684-dccba630e2f6?w=1200&q=80)' }}>
                <div className="event-hero-overlay"></div>
                <div className="event-hero-content">
                    <h1 className="event-page-title">HACKVERSE</h1>
                    <p className="event-page-subtitle">Immersive coding challenges and technical adventures</p>
                </div>
            </div>
            <div className="event-details">
                <section className="event-section">
                    <h2>About the Event</h2>
                    <p>Dive into the ultimate coding challenge! HACKVERSE is an immersive competitive programming event where you'll solve complex algorithmic problems, optimize code, and race against time. Test your skills across multiple rounds of increasing difficulty.</p>
                </section>
                <section className="event-section">
                    <h2>Event Details</h2>
                    <ul>
                        <li><strong>Duration:</strong> 4-6 hours</li>
                        <li><strong>Team Size:</strong> Individual</li>
                        <li><strong>Rounds:</strong> 3 (Elimination rounds)</li>
                        <li><strong>Platform:</strong> Online coding platform</li>
                    </ul>
                </section>
                <section className="event-section">
                    <h2>Challenge Areas</h2>
                    <ul>
                        <li>Data Structures & Algorithms</li>
                        <li>Dynamic Programming</li>
                        <li>Graph Theory</li>
                        <li>String Manipulation</li>
                        <li>Mathematical Problems</li>
                        <li>Optimization Challenges</li>
                    </ul>
                </section>
                <section className="event-section">
                    <h2>Rules & Guidelines</h2>
                    <ul>
                        <li>Any programming language allowed</li>
                        <li>No external help or collaboration</li>
                        <li>Internet access for documentation only</li>
                        <li>Code plagiarism will lead to disqualification</li>
                    </ul>
                </section>
                <button className="register-event-btn">Register Now</button>
            </div>
        </div>
    );
};

export default Hackverse;
