import React, { useState } from 'react';
import { AuthProvider } from './context/AuthContext';
import Header from './components/Header';
import TypingTest from './components/TypingTest';
import AuthModal from './components/AuthModal';
import './App.css';

function App() {
  const [showAuthModal, setShowAuthModal] = useState(false);
  const [authMode, setAuthMode] = useState<'login' | 'register'>('login');

  const handleAuthClick = () => {
    setAuthMode('login');
    setShowAuthModal(true);
  };

  const handleSwitchMode = () => {
    setAuthMode((prev) => (prev === 'login' ? 'register' : 'login'));
  };

  return (
    <AuthProvider>
      <div className="App">
        <Header onAuthClick={handleAuthClick} />
        <main className="main-content">
          <TypingTest />
        </main>
        {showAuthModal && (
          <AuthModal
            mode={authMode}
            onClose={() => setShowAuthModal(false)}
            onSwitchMode={handleSwitchMode}
          />
        )}
      </div>
    </AuthProvider>
  );
}

export default App;
