export interface FindAllFilesRequestDto {
    keyword: string;
    timeoutSeconds?: number;
}

/** Backend response of the "FindAllFiles" function. */
export type FindAllFilesResponse = string[];
