import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';

const Dashboard = () => {
    const navigate = useNavigate();
    const [showProfileModal, setShowProfileModal] = useState(false);

    const handleLogout = () => {
        navigate('/login');
    };

    return (
        <div className="green-mesh-bg" style={{
            minHeight: '100vh',
            display: 'flex',
            flexDirection: 'column',
            justifyContent: 'center',
            alignItems: 'center',
            textAlign: 'center',
            padding: '2rem',
            position: 'relative' // Ensure relative positioning for absolute children
        }}>
            {/* Profile Icon */}
            <div
                onClick={() => setShowProfileModal(true)}
                style={{
                    position: 'absolute',
                    top: '2rem',
                    right: '2rem',
                    width: '45px',
                    height: '45px',
                    borderRadius: '50%',
                    background: 'rgba(255, 255, 255, 0.8)',
                    border: '1px solid var(--glass-border)',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                    cursor: 'pointer',
                    backdropFilter: 'blur(4px)',
                    boxShadow: '0 4px 6px -1px rgba(0, 0, 0, 0.1)',
                    zIndex: 50
                }}
            >
                <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" style={{ color: 'var(--text-primary)' }}>
                    <path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"></path>
                    <circle cx="12" cy="7" r="4"></circle>
                </svg>
            </div>

            {/* Profile Modal */}
            {/* Profile Modal - Dropdown Style */}
            {showProfileModal && (
                <>
                    <div
                        style={{ position: 'fixed', inset: 0, zIndex: 90 }}
                        onClick={() => setShowProfileModal(false)}
                    />

                    <div
                        className="glass-card"
                        style={{
                            position: 'absolute',
                            top: '80px',
                            right: '2rem',
                            padding: '1rem',
                            minWidth: '150px',
                            textAlign: 'center',
                            zIndex: 100,
                            background: '#ffffff',
                            border: '1px solid rgba(0,0,0,0.1)',
                            boxShadow: '0 10px 15px -3px rgba(0, 0, 0, 0.1)'
                        }}
                    >
                        <button
                            onClick={() => navigate('/profile')}
                            className="primary-btn"
                            style={{
                                width: '100%',
                                background: 'transparent',
                                color: 'black',
                                boxShadow: 'none',
                                padding: '8px 16px',
                                fontSize: '1rem',
                                border: 'none',
                                borderRadius: '8px',
                                fontWeight: '600',
                                cursor: 'pointer',
                                marginBottom: '0.5rem'
                            }}
                        >
                            Profile
                        </button>
                        <button
                            onClick={handleLogout}
                            className="primary-btn"
                            style={{
                                width: '100%',
                                background: 'transparent',
                                color: 'black',
                                boxShadow: 'none',
                                padding: '8px 16px',
                                fontSize: '1rem',
                                border: 'none',
                                borderRadius: '8px',
                                fontWeight: '600',
                                cursor: 'pointer'
                            }}
                        >
                            Logout
                        </button>
                    </div>
                </>
            )}

            <div className="dashboard-content">
                <h1>Welcome to the Hack Portal Dashboard</h1>
                <p>You have successfully logged in.</p>
                <button
                    onClick={() => navigate('/start-exam')}
                    className="primary-btn"
                    style={{
                        marginTop: '30px',
                        marginLeft: 'auto',
                        marginRight: 'auto',
                        width: 'auto',
                        padding: '0 2rem',
                        height: '40px',
                        border: '1px solid black',
                        borderRadius: '10px',
                        fontSize: '1rem',
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'center',
                        background: 'transparent',
                        color: 'black'
                    }}
                >
                    Start Exam
                </button>
            </div>
        </div>
    );
};

export default Dashboard;
