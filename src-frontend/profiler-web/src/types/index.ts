export interface KeystrokeEvent {
    key: string;
    timestamp: number;
    type: 'keydown' | 'keyup';
}

export interface SubmitSessionRequest {
    userId?: string;
    platform: string;
    events: KeystrokeEvent[];
}

export interface IdentificationResult {
    user: string;
    confidence: number;
    message: string;
}
