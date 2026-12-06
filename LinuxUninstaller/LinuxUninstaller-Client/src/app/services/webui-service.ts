import { Injectable } from '@angular/core';

@Injectable({
    providedIn: 'root',
})
export class WebuiService {
    constructor() {}

    /**
     * @param functionName Bound function name in C#
     * @param args Input parameters
     * @returns Promise with C# results
     */
    call<T = any>(functionName: string, ...args: any[]): Promise<T> {
        return new Promise((resolve, reject) => {
            try {
                // Call webui.call with the function name and parameters
                // If there are multiple parameters, pass them as an array
                const result = webui.call(functionName, ...args);
                resolve(result);
            } catch (error) {
                reject(error);
            }
        });
    }

    /**
     * Call the function with JSON parameters.
     */
    async callJson<T = any>(functionName: string, data: any): Promise<T> {
        const result = await this.call<string>(functionName, JSON.stringify(data));
        return JSON.parse(result) as T;
    }

    /**
     * Upload files to the backend using chunking.
     */
    async uploadFileChunked(file: File, chunkSize: number = 1024 * 1024): Promise<any> {
        const totalChunks = Math.ceil(file.size / chunkSize);

        // 1. Start session
        const startResult = await this.callJson('startUpload', {
            fileName: file.name,
            totalChunks: totalChunks,
        });
        const sessionId = startResult.sessionId;

        // 2. Upload chunk
        for (let i = 0; i < totalChunks; i++) {
            const start = i * chunkSize;
            const end = Math.min(start + chunkSize, file.size);
            const chunk = file.slice(start, end);

            const chunkBase64 = await this.readChunkAsBase64(chunk);

            await this.callJson('uploadChunk', {
                sessionId: sessionId,
                chunkIndex: i,
                chunkData: chunkBase64,
                totalChunks: totalChunks,
            });
        }

        // 3. Finish upload
        const finishResult = await this.callJson('finishUpload', {
            sessionId: sessionId,
        });

        return finishResult;
    }

    /**
     * Read chunk as Base64
     */
    private readChunkAsBase64(chunk: Blob): Promise<string> {
        return new Promise((resolve, reject) => {
            const reader = new FileReader();
            reader.onload = (e: any) => {
                const base64 = e.target.result.split(',')[1];
                resolve(base64);
            };
            reader.onerror = reject;
            reader.readAsDataURL(chunk);
        });
    }
}
