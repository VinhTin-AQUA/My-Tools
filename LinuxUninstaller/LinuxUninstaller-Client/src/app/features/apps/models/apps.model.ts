export interface ApplicationInfo {
    name: string;
    packageName: string;
    version?: string | null;
    description?: string | null;
    publisher?: string | null;
    packageManager: string;
    architecture?: string | null;
    installDate?: Date | null;
    installLocation?: string | null;
    size?: number | null;
    isSystemPackage?: boolean | null;
}

export interface ApplicationRequestDto {
    appName: string | null;
}

/** Backend response of the "FindExecutable" function: a single executable path. */
export type FindExecutableResponse = string;

/** Backend response of the "FindUserFiles", "FindServices" and "FindRemainingFiles" functions. */
export type FindPathsResponse = string[];
