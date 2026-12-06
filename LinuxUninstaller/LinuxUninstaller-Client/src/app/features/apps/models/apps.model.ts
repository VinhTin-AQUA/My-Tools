export interface ApplicationInfo {
    Name: string;
    PackageName: string;
    Version?: string | null;
    Description?: string | null;
    Publisher?: string | null;
    PackageManager: string;
    Architecture?: string | null;
    InstallDate?: Date | null;
    InstallLocation?: string | null;
    Size?: number | null;
    IsSystemPackage?: boolean | null;
}
