import { useRef, useState, useEffect } from "react";
import ColorBends from "./ColorBends";
import "./Hero.css";
import logo from "../assets/SKI-Coimbatore-Logo.webp";

const Hero = () => {
    const [timeLeft, setTimeLeft] = useState({
        days: 0,
        hours: 0,
        minutes: 0,
        seconds: 0
    });

    useEffect(() => {
        const targetDate = new Date("March 3, 2026 00:00:00").getTime();

        const interval = setInterval(() => {
            const now = new Date().getTime();
            const difference = targetDate - now;

            if (difference > 0) {
                const days = Math.floor(difference / (1000 * 60 * 60 * 24));
                const hours = Math.floor((difference % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
                const minutes = Math.floor((difference % (1000 * 60 * 60)) / (1000 * 60));
                const seconds = Math.floor((difference % (1000 * 60)) / 1000);

                setTimeLeft({ days, hours, minutes, seconds });
            } else {
                clearInterval(interval);
            }
        }, 1000);

        return () => clearInterval(interval);
    }, []);

    return (
        <div className="hero-container">
            <ColorBends
                className="hero-background"

                rotation={100}
                autoRotate={0}
                speed={0.2}
                scale={2.5}
                frequency={1}
                warpStrength={1}
                mouseInfluence={0}
                parallax={0.5}
                noise={0.5}
            />
            <div className="hero-overlay"></div>
            <div className="hero-header">
                <img src={logo} alt="SKI Logo" className="hero-logo" />
                <div className="header-search-container">
                    <input type="text" placeholder="Search events..." className="header-search-input" />
                    <svg className="search-icon" width="20" height="20" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M21 21L15 15M17 10C17 13.866 13.866 17 10 17C6.13401 17 3 13.866 3 10C3 6.13401 6.13401 3 10 3C13.866 3 17 6.13401 17 10Z" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" />
                    </svg>
                </div>
                <button className="register-btn">
                    Register
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M5 12H19M19 12L12 5M19 12L12 19" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" />
                    </svg>
                </button>
            </div>
            <div className="hero-content">
                <h1 className="fiesta-text">HACKATHON '26</h1>
                <div className="countdown-container">
                    <p className="countdown-label">Event Starts In</p>
                    <div className="countdown-timer">
                        <div className="time-box">
                            <span className="time-value">{String(timeLeft.days).padStart(2, '0')}</span>
                            <span className="time-label">Days</span>
                        </div>
                        <div className="time-box">
                            <span className="time-value">{String(timeLeft.hours).padStart(2, '0')}</span>
                            <span className="time-label">Hours</span>
                        </div>
                        <div className="time-box">
                            <span className="time-value">{String(timeLeft.minutes).padStart(2, '0')}</span>
                            <span className="time-label">Minutes</span>
                        </div>
                        <div className="time-box">
                            <span className="time-value">{String(timeLeft.seconds).padStart(2, '0')}</span>
                            <span className="time-label">Seconds</span>
                        </div>
                    </div>
                </div>
            </div>
            <div className="hero-footer">
                <div className="hero-info-item">
                    <span className="info-text">20, 21 February 2026</span>
                    <div className="info-line"></div>
                </div>
                <div className="hero-info-item">
                    <span className="info-text">Sri Krishna College of Engineering and Technology, Coimbatore</span>
                    <div className="info-line"></div>
                </div>
                <div className="hero-info-item">
                    <span className="info-text">Registrations open</span>
                    <div className="info-line"></div>
                </div>
            </div>
        </div>
    );
};

export default Hero;
