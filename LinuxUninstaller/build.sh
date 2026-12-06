
#!/bin/bash

set -e

# ==========================================
# CONFIGURATION
# ==========================================

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

PUBLISH_FOLDER_LINUX="publish/LinuxUninstaller-linux"

FRONTEND_DIR="$SCRIPT_DIR/LinuxUninstaller-Client"
BACKEND_DIR="$SCRIPT_DIR/LinuxUninstaller/LinuxUninstaller"

FRONTEND_DIST="$FRONTEND_DIR/dist/LinuxUninstaller-Client/browser"
WWWROOT="$BACKEND_DIR/wwwroot"
PUBLISH_DIR="$SCRIPT_DIR/$PUBLISH_FOLDER_LINUX"

echo "=========================================="
echo "SCRIPT_DIR: $SCRIPT_DIR"
echo "FRONTEND_DIR: $FRONTEND_DIR"
echo "BACKEND_DIR: $BACKEND_DIR"
echo "PUBLISH_DIR: $PUBLISH_DIR"
echo "=========================================="

# ==========================================
# BUILD FRONTEND
# ==========================================

echo "[1/2] Building frontend..."

cd "$FRONTEND_DIR"

npm install
npm run build -- --configuration=production

# Check frontend output
if [ ! -d "$FRONTEND_DIST" ]; then
    echo "ERROR: Frontend dist not found: $FRONTEND_DIST"
    exit 1
fi

# Copy frontend to backend wwwroot
mkdir -p "$WWWROOT"

rm -rf "$WWWROOT"/*

cp -R "$FRONTEND_DIST/." "$WWWROOT/"

echo "Frontend build completed."

# ==========================================
# BUILD BACKEND
# ==========================================

echo "[2/2] Building backend..."

# Safety check
if [ ! -f "$BACKEND_DIR/"*.csproj ]; then
    echo "ERROR: Backend csproj not found."
    exit 1
fi

# Remove old publish directory
if [ -d "$PUBLISH_DIR" ]; then
    rm -rf "$PUBLISH_DIR"
fi

cd "$BACKEND_DIR"

dotnet publish \
    -c Release \
    -r linux-x64 \
    -o "$PUBLISH_DIR"

echo "=========================================="
echo "BUILD COMPLETED SUCCESSFULLY!"
echo "Output: $PUBLISH_DIR"
echo "=========================================="


# if [ -f "$SCRIPT_DIR/$PUBLISH_FOLDER_LINUX/QuickTools.Desktop" ]; then
#     mv \
#         "$SCRIPT_DIR/$PUBLISH_FOLDER_LINUX/QuickTools.Desktop" \
#         "$SCRIPT_DIR/$PUBLISH_FOLDER_LINUX/QuickTools"
# else
#     echo "ERROR: QuickTools.Desktop not found."
#     exit 1
# fi
