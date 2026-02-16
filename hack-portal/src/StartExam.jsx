import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';

const StartExam = () => {
    const navigate = useNavigate();
    const [agreed, setAgreed] = useState(false);

    const handleStart = () => {
        if (agreed) {
            // Logic to start the exam would go here
            alert("Exam started! (This is a demo)");
        } else {
            alert("Please agree to the instructions first.");
        }
    };

    return (
        <div style={{
            minHeight: '100vh',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            background: 'var(--background-dark)', // Using CSS variable
            padding: '2rem'
        }}>
            <div className="glass-card" style={{
                maxWidth: '600px',
                width: '100%',
                padding: '3rem',
                textAlign: 'left'
            }}>
                <div className="cyber-badge" style={{ marginBottom: '1rem' }}>
                    <span>Exam Portal</span>
                </div>

                <h1 style={{
                    fontSize: '2rem',
                    fontWeight: '700',
                    color: 'var(--text-primary)',
                    marginBottom: '1.5rem'
                }}>
                    Final Assessment
                </h1>

                <div style={{
                    background: 'rgba(0,0,0,0.02)',
                    padding: '1.5rem',
                    borderRadius: '12px',
                    border: '1px solid var(--glass-border)',
                    marginBottom: '2rem'
                }}>
                    <h3 style={{ color: 'var(--text-primary)', marginTop: 0 }}>Instructions:</h3>
                    <ul style={{
                        color: 'var(--text-secondary)',
                        lineHeight: '1.6',
                        paddingLeft: '1.2rem'
                    }}>
                        <li>Ensure you have a stable internet connection.</li>
                        <li>Do not switch tabs or windows during the exam.</li>
                        <li>The exam will be auto-submitted if time runs out.</li>
                        <li>Malpractice of any kind will result in disqualification.</li>
                    </ul>
                </div>

                <div style={{ marginBottom: '2rem' }}>
                    <label style={{
                        display: 'flex',
                        alignItems: 'center',
                        gap: '0.75rem',
                        cursor: 'pointer',
                        color: 'var(--text-primary)'
                    }}>
                        <input
                            type="checkbox"
                            checked={agreed}
                            onChange={(e) => setAgreed(e.target.checked)}
                            style={{ width: 'auto' }}
                        />
                        I have read and agree to the instructions.
                    </label>
                </div>

                <div style={{ display: 'flex', gap: '1rem' }}>
                    <button
                        onClick={() => navigate('/dashboard')}
                        style={{
                            background: 'transparent',
                            border: '1px solid var(--glass-border)',
                            color: 'var(--text-primary)',
                            padding: '10px 24px',
                            borderRadius: '9999px',
                            cursor: 'pointer',
                            fontWeight: '600'
                        }}
                    >
                        Cancel
                    </button>
                    <button
                        onClick={handleStart}
                        className="primary-btn"
                        style={{ flex: 1, opacity: agreed ? 1 : 0.6, cursor: agreed ? 'pointer' : 'not-allowed' }}
                    >
                        Start Exam
                    </button>
                </div>
            </div>
        </div>
    );
};

export default StartExam;
