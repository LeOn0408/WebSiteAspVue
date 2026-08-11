export interface User {
    id: number;
    userName: string;
    firstName?: string;
    lastName?: string;
    email: string;
    isAdmin?: boolean;
}

export interface AuthResponse {
    success: boolean;
    user: User;
    errorMessage?: string;
}