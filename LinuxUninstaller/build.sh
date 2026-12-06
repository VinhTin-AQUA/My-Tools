#!/bin/bash

cd "LinuxUninstaller-Client" || exit 1

ng build

cd ..

rm -rf LinuxUninstaller/LinuxUninstaller/wwwroot/*

cp -a "LinuxUninstaller-Client/dist/LinuxUninstaller-Client/browser/." LinuxUninstaller/LinuxUninstaller/wwwroot/

