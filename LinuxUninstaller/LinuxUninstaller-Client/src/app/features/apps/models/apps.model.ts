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
