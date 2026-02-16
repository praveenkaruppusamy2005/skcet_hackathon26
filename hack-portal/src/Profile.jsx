import React from 'react';
import { useNavigate } from 'react-router-dom';

const Profile = () => {
    const navigate = useNavigate();

    // Dummy data for demonstration
    const studentInfo = {
        name: "Alex Johnson",
        email: "alex.j@example.com",
        rollNumber: "CS2024001",
        avatar: "https://api.dicebear.com/7.x/avataaars/svg?seed=Alex"
    };

    const stats = {
        contestScore: 85,
        totalQuestions: 10,
        solved: 8,
        accuracy: "92%",
        rank: 12
    };

    const leaderboard = [
        { rank: 1, name: "Sarah Smith", score: 100 },
        { rank: 2, name: "Mike Chen", score: 98 },
        { rank: 3, name: "Emily Davis", score: 95 },
        { rank: 4, name: "James Wilson", score: 92 },
        { rank: 5, name: "Anita Raj", score: 90 },
        { rank: 6, name: "David Kim", score: 88 },
        { rank: 7, name: "Priya Patel", score: 87 },
        { rank: 8, name: "John Doe", score: 86 },
        { rank: 9, name: "Lisa Wong", score: 85 },
        { rank: 10, name: "Rahul Gupta", score: 84 },
        { rank: 11, name: "Maria Garcia", score: 82 },
        { rank: 12, name: "Alex Johnson", score: 80, isCurrentUser: true }, // Current User
        { rank: 13, name: "Tom Brown", score: 78 },
        { rank: 14, name: "Sneha Reddy", score: 75 },
        { rank: 15, name: "Chris Lee", score: 70 },
    ];

    return (
        <div style={{ padding: '2rem', minHeight: '100vh', background: '#ffffff' }}>
            {/* Top Navigation Bar */}
            <div style={{
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'center',
                marginBottom: '2rem',
                maxWidth: '1000px',
                margin: '0 auto 2rem auto'
            }}>
                <button
                    onClick={() => navigate('/dashboard')}
                    style={{
                        background: 'transparent',
                        border: 'none',
                        color: 'var(--text-primary)',
                        cursor: 'pointer',
                        display: 'flex',
                        alignItems: 'center',
                        gap: '0.5rem',
                        fontSize: '1rem',
                        fontWeight: '600'
                    }}
                >
                    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                        <path d="M19 12H5M12 19l-7-7 7-7" />
                    </svg>
                    Back to Dashboard
                </button>
                <div className="cyber-badge">Student Profile</div>
            </div>

            <div style={{
                display: 'grid',
                gridTemplateColumns: '1fr 2fr',
                gap: '2rem',
                maxWidth: '1000px',
                margin: '0 auto'
            }}>

                {/* Left Column: Profile Card */}
                <div className="glass-card" style={{ padding: '2rem', textAlign: 'center', height: 'fit-content' }}>
                    <div style={{
                        width: '100px',
                        height: '100px',
                        borderRadius: '50%',
                        background: '#f0fdf4',
                        margin: '0 auto 1.5rem auto',
                        overflow: 'hidden',
                        border: '4px solid rgba(34, 197, 94, 0.2)'
                    }}>
                        <img src={studentInfo.avatar} alt="Profile" style={{ width: '100%', height: '100%' }} />
                    </div>
                    <h2 style={{ margin: '0 0 0.5rem 0', color: 'var(--text-primary)' }}>{studentInfo.name}</h2>
                    <p style={{ color: 'var(--text-secondary)', marginBottom: '0.5rem' }}>{studentInfo.email}</p>
                    <p style={{ color: 'var(--text-secondary)', fontWeight: '600', fontSize: '0.9rem' }}>Roll: {studentInfo.rollNumber}</p>

                    <div style={{ marginTop: '2rem', borderTop: '1px solid var(--glass-border)', paddingTop: '1.5rem' }}>
                        <div style={{ marginBottom: '1rem' }}>
                            <div style={{ color: 'var(--text-secondary)', fontSize: '0.9rem' }}>Current Rank</div>
                            <div style={{ fontSize: '2rem', fontWeight: '700', color: '#22c55e' }}>#{stats.rank}</div>
                        </div>
                    </div>
                </div>

                {/* Right Column: Stats & Leaderboard */}
                <div style={{ display: 'flex', flexDirection: 'column', gap: '2rem' }}>

                    {/* Stats Grid */}
                    <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: '1rem' }}>
                        <div className="glass-card" style={{ padding: '1.5rem', textAlign: 'center' }}>
                            <div style={{ color: 'var(--text-secondary)', marginBottom: '0.5rem', fontSize: '0.9rem' }}>Score</div>
                            <div style={{ fontSize: '1.5rem', fontWeight: '700', color: 'var(--text-primary)' }}>{stats.contestScore}</div>
                        </div>
                        <div className="glass-card" style={{ padding: '1.5rem', textAlign: 'center' }}>
                            <div style={{ color: 'var(--text-secondary)', marginBottom: '0.5rem', fontSize: '0.9rem' }}>Solved</div>
                            <div style={{ fontSize: '1.5rem', fontWeight: '700', color: 'var(--text-primary)' }}>{stats.solved}/{stats.totalQuestions}</div>
                        </div>
                        <div className="glass-card" style={{ padding: '1.5rem', textAlign: 'center' }}>
                            <div style={{ color: 'var(--text-secondary)', marginBottom: '0.5rem', fontSize: '0.9rem' }}>Accuracy</div>
                            <div style={{ fontSize: '1.5rem', fontWeight: '700', color: 'var(--text-primary)' }}>{stats.accuracy}</div>
                        </div>
                    </div>

                    {/* Leaderboard Section */}
                    <div className="glass-card" style={{ padding: '2rem', flex: 1 }}>
                        <h3 style={{ marginTop: 0, marginBottom: '1.5rem', display: 'flex', alignItems: 'center', gap: '0.5rem' }}>
                            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="#eab308" strokeWidth="2">
                                <path d="M6 9H4.5a2.5 2.5 0 0 1 0-5H6M18 9h1.5a2.5 2.5 0 0 0 0-5H18M4 22h16v-1a1 1 0 0 0-1-1H5a1 1 0 0 0-1 1v1ZM2 10.68V22M22 10.68V22M12 2a5 5 0 0 0-4.47 7.62l.85 1.51L12 18l3.62-6.87.85-1.51A5 5 0 0 0 12 2Z" />
                            </svg>
                            Live Leaderboard
                        </h3>

                        <div style={{ display: 'flex', flexDirection: 'column', gap: '0.75rem' }}>
                            <div style={{ display: 'grid', gridTemplateColumns: '0.5fr 2fr 1fr', padding: '0 1rem', color: 'var(--text-secondary)', fontSize: '0.85rem', fontWeight: '600' }}>
                                <div>RANK</div>
                                <div>PARTICIPANT</div>
                                <div style={{ textAlign: 'right' }}>SCORE</div>
                            </div>

                            {leaderboard.map((user) => (
                                <div
                                    key={user.rank}
                                    style={{
                                        display: 'grid',
                                        gridTemplateColumns: '0.5fr 2fr 1fr',
                                        padding: '1rem',
                                        background: user.isCurrentUser ? 'rgba(34, 197, 94, 0.1)' : 'rgba(255,255,255,0.5)',
                                        borderRadius: '8px',
                                        alignItems: 'center',
                                        border: user.isCurrentUser ? '1px solid rgba(34, 197, 94, 0.3)' : '1px solid transparent'
                                    }}
                                >
                                    <div style={{ fontWeight: '700', color: user.rank <= 3 ? '#eab308' : 'var(--text-secondary)' }}>
                                        #{user.rank}
                                    </div>
                                    <div style={{ fontWeight: '600', color: 'var(--text-primary)' }}>
                                        {user.name}
                                        {user.isCurrentUser && <span style={{ fontSize: '0.75rem', marginLeft: '0.5rem', color: '#22c55e' }}>(You)</span>}
                                    </div>
                                    <div style={{ textAlign: 'right', fontWeight: '700' }}>{user.score}</div>
                                </div>
                            ))}
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default Profile;
