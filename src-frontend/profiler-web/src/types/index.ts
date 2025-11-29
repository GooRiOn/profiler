export interface KeystrokeEvent {
    key: string;
    timestamp: number;
    type: 'keydown' | 'keyup';
}

export interface SubmitSessionRequest {
    userId?: string; // Opcjonalne dla Incognito
    platform: string;
    events: KeystrokeEvent[];
}

export interface IdentificationResult {
    user: string;
    confidence: number;
    message: string;
}
