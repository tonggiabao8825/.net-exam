#!/bin/bash

# =============================================
# Setup Script for Employee Management System
# =============================================

echo "╔════════════════════════════════════════════════════════════╗"
echo "║     Employee Management System - Setup Script             ║"
echo "╚════════════════════════════════════════════════════════════╝"
echo ""

# Check if .NET is installed
if ! command -v dotnet &> /dev/null
then
    echo "⚠ .NET SDK chưa được cài đặt!"
    echo ""
    echo "Vui lòng chọn một trong các cách sau để cài đặt .NET SDK:"
    echo ""
    echo "1. Cài đặt qua snap (khuyến nghị):"
    echo "   sudo snap install dotnet-sdk --classic --channel=8.0"
    echo ""
    echo "2. Cài đặt qua apt:"
    echo "   sudo apt install dotnet-sdk-8.0"
    echo ""
    echo "3. Tải từ Microsoft:"
    echo "   https://dotnet.microsoft.com/download"
    echo ""
    exit 1
fi

# Display .NET version
echo "✓ .NET SDK đã được cài đặt:"
dotnet --version
echo ""

# Navigate to project directory
cd "$(dirname "$0")"

# Restore packages
echo "📦 Đang restore NuGet packages..."
dotnet restore

if [ $? -ne 0 ]; then
    echo "✗ Restore packages thất bại!"
    exit 1
fi

echo "✓ Restore packages thành công!"
echo ""

# Build project
echo "🔨 Đang build project..."
dotnet build

if [ $? -ne 0 ]; then
    echo "✗ Build thất bại!"
    exit 1
fi

echo "✓ Build thành công!"
echo ""

# Create Exports directory if not exists
if [ ! -d "Exports" ]; then
    mkdir Exports
    echo "✓ Đã tạo thư mục Exports/"
fi

echo ""
echo "╔════════════════════════════════════════════════════════════╗"
echo "║                   SETUP HOÀN TẤT!                          ║"
echo "╠════════════════════════════════════════════════════════════╣"
echo "║  Chạy chương trình:                                        ║"
echo "║  $ ./run.sh                                                ║"
echo "║  hoặc                                                      ║"
echo "║  $ dotnet run                                              ║"
echo "╚════════════════════════════════════════════════════════════╝"
echo ""
