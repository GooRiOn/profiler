import { useState, useCallback, useEffect } from 'react';
import type { KeystrokeEvent } from '../types';

export const useKeystrokeRecorder = () => {
    const [events, setEvents] = useState<KeystrokeEvent[]>([]);
    const [isRecording, setIsRecording] = useState(false);

    // Funkcja resetująca bufor (np. po wysłaniu danych)
    const startRecording = useCallback(() => {
        setEvents([]);
        setIsRecording(true);
    }, []);

    const stopRecording = useCallback(() => {
        setIsRecording(false);
        return events; // Zwraca zebrane dane
    }, [events]);

    useEffect(() => {
        if (!isRecording) return;

        const handleKeyDown = (e: KeyboardEvent) => {
            // Ignorujemy przytrzymanie klawisza (auto-repeat), bo to psuje Dwell Time
            if (e.repeat) return; 

            const event: KeystrokeEvent = {
                key: e.key,
                timestamp: Date.now(),
                type: 'keydown'
            };
            setEvents(prev => [...prev, event]);
        };

        const handleKeyUp = (e: KeyboardEvent) => {
            const event: KeystrokeEvent = {
                key: e.key,
                timestamp: Date.now(),
                type: 'keyup'
            };
            setEvents(prev => [...prev, event]);
        };

        window.addEventListener('keydown', handleKeyDown);
        window.addEventListener('keyup', handleKeyUp);

        return () => {
            window.removeEventListener('keydown', handleKeyDown);
            window.removeEventListener('keyup', handleKeyUp);
        };
    }, [isRecording]);

    return { events, startRecording, stopRecording, isRecording };
};
