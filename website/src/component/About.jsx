import { useEffect, useRef, useState } from "react";
import "./About.css";
import gradientImage from "../assets/3D レンダリング _ Unsplash.jpg";
import BlurText from "./BlurText";

const About = () => {
    const [isVisible, setIsVisible] = useState(false);
    const sectionRef = useRef(null);

    useEffect(() => {
        const observer = new IntersectionObserver(
            ([entry]) => {
                if (entry.isIntersecting) {
                    setIsVisible(true);
                }
            },
            {
                threshold: 0.2
            }
        );

        if (sectionRef.current) {
            observer.observe(sectionRef.current);
        }

        return () => {
            if (sectionRef.current) {
                observer.unobserve(sectionRef.current);
            }
        };
    }, []);

    return (
        <div className="about-container" ref={sectionRef}>
            <div className={`about-content ${isVisible ? 'animate' : ''}`}>
                <div className="about-left">
                    <BlurText
                        text="About HACKATHON'26"
                        delay={0}
                        stepDuration={0.8}
                        animateBy="words"
                        direction="left"
                        className="about-label"
                        style={{ marginBottom: '2rem' }}
                    />
                    <div className="about-title">
                        <BlurText
                            text="Welcome to our biggest"
                            delay={0}
                            stepDuration={0.8}
                            animateBy="words"
                            direction="left"
                            className="title-blur"
                            style={{ flexWrap: 'nowrap', gap: '15px' }}
                        />
                        <BlurText
                            text="Techno Cultural Fest"
                            delay={0}
                            stepDuration={0.8}
                            animateBy="words"
                            direction="left"
                            className="title-blur"
                            style={{ flexWrap: 'nowrap', gap: '15px' }}
                        />
                        <BlurText
                            text="HACKATHON'26"
                            delay={0}
                            stepDuration={0.8}
                            animateBy="words"
                            direction="left"
                            className="title-blur about-highlight"
                            style={{ flexWrap: 'nowrap', color: '#3b82f6', marginTop: '1rem', gap: '15px' }}
                        />
                    </div>
                </div>
                <div className="about-bottom">
                    <div className="about-image">
                        <img src={gradientImage} alt="Gradient" />
                    </div>
                    <div className="about-right">
                        <div className="about-description">
                            <BlurText
                                text="HACKATHON'26"
                                as="span"
                                delay={0}
                                stepDuration={0.8}
                                animateBy="words"
                                direction="left"
                                style={{ display: 'inline', color: '#3b82f6', fontWeight: 'bold' }}
                            />
                            <BlurText
                                text=" is the ultimate celebration of technology, culture, and innovation! Hosted by "
                                as="span"
                                delay={0}
                                stepDuration={0.8}
                                animateBy="words"
                                direction="left"
                                style={{ display: 'inline' }}
                            />
                            <BlurText
                                text="Sri Krishna College of Engineering and Technology"
                                as="span"
                                delay={0}
                                stepDuration={0.8}
                                animateBy="words"
                                direction="left"
                                style={{ display: 'inline', color: '#3b82f6', fontWeight: 'bold' }}
                            />
                            <BlurText
                                text=", this international techno-cultural fest promises an electrifying experience with a diverse lineup of technical, non-technical, and cultural events across multiple disciplines."
                                as="span"
                                delay={0}
                                stepDuration={0.8}
                                animateBy="words"
                                direction="left"
                                style={{ display: 'inline' }}
                            />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default About;
