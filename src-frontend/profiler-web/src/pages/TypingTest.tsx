import React, { useState, useEffect } from 'react';
import { useKeystrokeRecorder } from '../hooks/useKeystrokeRecorder';
import axios from 'axios';
import { IdentificationResult } from '../types';

// Przykładowy tekst (w przyszłości pobierany z API)
const TARGET_TEXT = "The quick brown fox jumps over the lazy dog";

// Adres twojego API (można przenieść do .env)
const API_URL = "http://localhost:5000/api/profiler";

export const TypingTest = ({ mode }: { mode: 'train' | 'identify' }) => {
    const [inputText, setInputText] = useState('');
    const [result, setResult] = useState<IdentificationResult | null>(null);
    const { events, startRecording, stopRecording, isRecording } = useKeystrokeRecorder();

    // Start nagrywania przy pierwszym znaku lub wejściu na stronę
    useEffect(() => {
        startRecording();
    }, []);


    const token = localStorage.getItem('token'); // Pobierz token

await axios.post(`${API_URL}/session`, {
    platform: 'Web Client',
    events: collectedEvents
}, {
    headers: {
        // Dołącz token do nagłówka
        Authorization: `Bearer ${token}` 
    }
});

    const handleChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
        const value = e.target.value;
        setInputText(value);

        // Koniec testu, gdy tekst jest przepisany
        if (value.length >= TARGET_TEXT.length) {
            const collectedEvents = stopRecording(); // Pobierz "surówkę"
            
            // Wyślij do backendu
            try {
                if (mode === 'identify') {
                    const response = await axios.post(`${API_URL}/identify`, {
                        platform: 'Web Client',
                        events: collectedEvents
                    });
                    setResult(response.data);
                } else {
                    // Tryb treningowy - tu normalnie brałbyś ID zalogowanego usera
                    await axios.post(`${API_URL}/session`, {
                        userId: 'test-user-from-react', 
                        platform: 'Web Client',
                        events: collectedEvents
                    });
                    alert("Sesja treningowa zapisana!");
                    setInputText('');
                    startRecording(); // Reset
                }
            } catch (err) {
                console.error(err);
                alert("Błąd połączenia z backendem");
            }
        }
    };

    return (
        <div style={{ padding: '2rem', fontFamily: 'monospace', fontSize: '1.5rem' }}>
            <h1>{mode === 'identify' ? "Tryb Incognito (Kim jesteś?)" : "Tryb Treningowy"}</h1>
            
            {/* Wyświetlanie tekstu wzorcowego */}
            <div style={{ marginBottom: '1rem', color: '#666' }}>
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
            />

            {/* Wynik identyfikacji */}
            {result && (
                <div style={{ marginTop: '20px', padding: '20px', border: '2px solid blue' }}>
                    <h3>Wynik analizy:</h3>
                    <p>Użytkownik: <strong>{result.user}</strong></p>
                    <p>Pewność: <strong>{result.confidence.toFixed(2)}%</strong></p>
                    <button onClick={() => window.location.reload()}>Spróbuj ponownie</button>
                </div>
            )}
        </div>
    );
};
