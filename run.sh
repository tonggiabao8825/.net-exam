#!/bin/bash

# =============================================
# Run Script for Employee Management System
# =============================================

cd "$(dirname "$0")"

# Check if .NET is installed
if ! command -v dotnet &> /dev/null
then
    echo "✗ .NET SDK chưa được cài đặt!"
    echo "Vui lòng chạy setup.sh trước:"
    echo "  $ ./setup.sh"
    exit 1
fi

# Run the application
clear
echo "🚀 Starting Employee Management System..."
echo ""
dotnet run
