import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import skiLogo from './assets/SKI-Coimbatore-Logo.webp';

const Login = () => {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const navigate = useNavigate();

  const handleLogin = (e) => {
    e.preventDefault();
    // TODO: Implement actual authentication
    console.log('Logging in with:', username, password);
    navigate('/home');
  };

  return (
    <div className="split-screen-container">
      {/* Left Sidebar - Visual Background Only */}
      <div className="login-sidebar">
        {/* No content, just background styles from CSS */}
      </div>

      {/* Right Sidebar - Minimal Form */}
      <div className="login-form-container">
        <div className="form-wrapper">
          <div style={{ marginBottom: '2rem', textAlign: 'center' }}>
            <img src={skiLogo} alt="SKI Coimbatore Logo" style={{ height: '80px', objectFit: 'contain' }} />
          </div>
          <h2 style={{ fontSize: '2rem', marginBottom: '2.5rem', textAlign: 'left' }}>Login</h2>

          <form onSubmit={handleLogin}>
            <div style={{ marginBottom: '1.5rem' }}>
              <label className="input-label">Username</label>
              <input
                type="text"
                placeholder="Enter your username"
                value={username}
                onChange={(e) => setUsername(e.target.value)}
                required
              />
            </div>

            <div style={{ marginBottom: '2.5rem', position: 'relative' }}>
              <label className="input-label">Password</label>
              <input
                type={showPassword ? "text" : "password"}
                placeholder="Enter your password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
              />
              <button
                type="button"
                onClick={() => setShowPassword(!showPassword)}
                style={{ position: 'absolute', right: '12px', top: '38px', background: 'none', border: 'none', cursor: 'pointer', color: '#64748b' }}
              >
                {showPassword ? (
                  <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2"><path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19m-6.72-1.07a3 3 0 1 1-4.24-4.24M1 1l22 22" /></svg>
                ) : (
                  <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"></path><circle cx="12" cy="12" r="3"></circle></svg>
                )}
              </button>
            </div>

            <button type="submit" className="primary-btn">
              Login
            </button>
          </form>
        </div>
      </div>
    </div>
  );
};

export default Login;
