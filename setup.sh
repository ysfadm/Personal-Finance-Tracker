#!/bin/bash

echo "============================================"
echo " Personal Finance Tracker - Setup Script"
echo "============================================"
echo ""

# Check .NET SDK
echo "Checking .NET SDK..."
if ! command -v dotnet &> /dev/null; then
    echo "ERROR: .NET SDK not found!"
    echo "Please install .NET 10 SDK from https://dotnet.microsoft.com/"
    exit 1
fi
dotnet --version
echo "✓ .NET SDK found"
echo ""

# Restore packages
echo "Restoring NuGet packages..."
dotnet restore
if [ $? -ne 0 ]; then
    echo "ERROR: Failed to restore packages"
    exit 1
fi
echo "✓ Packages restored"
echo ""

# Build
echo "Building solution..."
dotnet build --configuration Release
if [ $? -ne 0 ]; then
    echo "ERROR: Build failed"
    exit 1
fi
echo "✓ Build successful"
echo ""

echo "============================================"
echo " Setup Complete!"
echo "============================================"
echo ""
echo "To run the application:"
echo "  dotnet run"
echo ""
