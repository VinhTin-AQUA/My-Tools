export interface WebUIResponse<T> {
    title: string;
    description: string;
    action: string;
    success: boolean;
    data?: T;
}

export interface Notification<T> {
    action: string;
    isSuccess: boolean;
    title: string;
    message: string;
    data: T;
}
