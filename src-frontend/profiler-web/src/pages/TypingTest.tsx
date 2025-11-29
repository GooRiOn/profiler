import React, { useState, useEffect } from 'react';
import { useKeystrokeRecorder } from '../hooks/useKeystrokeRecorder';
import axios from 'axios';
import type { IdentificationResult } from '../types';

// Pobieramy URL z .env lub fallback
const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5198/api';

// Tekst do przepisania
const TARGET_TEXT = "The quick brown fox jumps over the lazy dog";

export const TypingTest = ({ mode }: { mode: 'train' | 'identify' }) => {
    const [inputText, setInputText] = useState('');
    const [result, setResult] = useState<IdentificationResult | null>(null);
    
    // Hook do nagrywania
    const { startRecording, stopRecording } = useKeystrokeRecorder();

    // Start nagrywania przy wejściu na stronę
    useEffect(() => {
        startRecording();
    }, [startRecording]);

    // TU BYŁ BŁĄD: Dodaliśmy słowo kluczowe 'async' przed funkcją
    const handleChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
        const value = e.target.value;
        setInputText(value);

        // Sprawdzamy czy tekst jest skończony
        if (value.length >= TARGET_TEXT.length) {
            const collectedEvents = stopRecording(); // Pobierz dane
            
            try {
                // Pobieramy token (potrzebny tylko do treningu, ale nie zaszkodzi w identify)
                const token = localStorage.getItem('token');

                if (mode === 'identify') {
                    // Tryb Incognito
                    const response = await axios.post(`${API_BASE_URL}/profiler/identify`, {
                        platform: 'Web Client',
                        events: collectedEvents
                    });
                    setResult(response.data);
                } else {
                    // Tryb Treningowy (wymaga Autoryzacji)
                    if (!token) {
                        alert("Musisz być zalogowany, aby trenować!");
                        return;
                    }

                    await axios.post(`${API_BASE_URL}/profiler/session`, {
                        // userId jest brany z tokena na backendzie, tu można pominąć lub dać cokolwiek
                        platform: 'Web Client',
                        events: collectedEvents
                    }, {
                        headers: {
                            Authorization: `Bearer ${token}` // <--- Wysyłamy Token JWT
                        }
                    });

                    alert("Sesja treningowa zapisana!");
                    // Reset po sukcesie
                    setInputText('');
                    startRecording(); 
                }
            } catch (err) {
                console.error(err);
                alert("Błąd połączenia z backendem");
                // Restart nagrywania w przypadku błędu, żeby użytkownik mógł spróbować ponownie
                startRecording();
            }
        }
    };

    return (
        <div style={{ padding: '2rem', fontFamily: 'monospace', fontSize: '1.5rem' }}>
            <h1>{mode === 'identify' ? "Tryb Incognito (Kim jesteś?)" : "Tryb Treningowy"}</h1>
            
            {/* Wyświetlanie tekstu wzorcowego */}
            <div style={{ marginBottom: '1rem', color: '#666', userSelect: 'none' }}>
                {TARGET_TEXT.split('').map((char, index) => {
                    let color = '#666';
                    if (index < inputText.length) {
                        color = inputText[index] === char ? 'green' : 'red';
                    }
                    return <span key={index} style={{ color }}>{char}</span>;
                })}
            </div>

            {/* Input do pisania */}
            <input 
                autoFocus
                value={inputText}
                onChange={handleChange}
                style={{ width: '100%', padding: '10px', fontSize: '1.2rem' }}
                placeholder="Zacznij pisać..."
                disabled={!!result}
                autoComplete="off"
            />

            {/* Wynik identyfikacji */}
            {result && (
                <div style={{ marginTop: '20px', padding: '20px', border: '2px solid blue' }}>
                    <h3>Wynik analizy:</h3>
                    <p>Rozpoznano: <strong>{result.user}</strong></p>
                    <p>Pewność: <strong>{result.confidence.toFixed(2)}%</strong></p>
                    <p>{result.message}</p>
                    <button 
                        onClick={() => { setResult(null); setInputText(''); startRecording(); }}
                        style={{ padding: '10px 20px', cursor: 'pointer' }}
                    >
                        Spróbuj ponownie
                    </button>
                </div>
            )}
        </div>
    );
};

