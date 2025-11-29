import React, { useState } from 'react';
import axios from 'axios';
import { useNavigate } from 'react-router-dom';

export const Login = () => {
    const [username, setUsername] = useState('');
    const [password, setPassword] = useState('');
    const navigate = useNavigate();

    const handleLogin = async (e: React.FormEvent) => {
        e.preventDefault();
        try {
            const res = await axios.post('http://localhost:5198/api/auth/login', {
                username, password
            });
            // Zapisujemy token w localStorage
            localStorage.setItem('token', res.data.token);
            localStorage.setItem('username', res.data.username);
            alert('Zalogowano!');
            navigate('/train');
        } catch (err) {
            alert('Błąd logowania');
        }
    };

    const handleRegister = async () => {
        try {
            await axios.post('http://localhost:5198/api/auth/register', {
                username, password
            });
            alert('Zarejestrowano! Teraz się zaloguj.');
        } catch (err) {
            alert('Użytkownik już istnieje.');
        }
    };

    return (
        <div style={{ padding: 20 }}>
            <h2>Zaloguj się, aby trenować model</h2>
            <form onSubmit={handleLogin}>
                <input 
                    placeholder="Login" 
                    value={username} onChange={e => setUsername(e.target.value)} 
                    style={{ display: 'block', margin: '10px 0', padding: 5 }}
                />
                <input 
                    type="password" placeholder="Hasło" 
                    value={password} onChange={e => setPassword(e.target.value)} 
                    style={{ display: 'block', margin: '10px 0', padding: 5 }}
                />
                <button type="submit">Zaloguj</button>
                <button type="button" onClick={handleRegister} style={{ marginLeft: 10 }}>Rejestracja</button>
            </form>
        </div>
    );
};

