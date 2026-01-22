#!/bin/bash
echo "===================================="
echo "  INSTALLING OFFSHORE JSA PACKAGES  "
echo "===================================="

# Install .NET 8 if not exists
if ! command -v dotnet &> /dev/null; then
    echo "Installing .NET 8..."
    wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
    chmod +x dotnet-install.sh
    ./dotnet-install.sh --channel 8.0
fi

# Create project file
echo "[1] Creating project file..."
cat > JSAMonitoringOffshore.csproj << 'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
    <PackageReference Include="Microsoft.ML" Version="3.0.0" />
    <PackageReference Include="MQTTnet" Version="4.3.6.4" />
    <PackageReference Include="OpenCvSharp4" Version="4.10.0.20241108" />
    <PackageReference Include="OpenCvSharp4.runtime.linux" Version="4.10.0.20241108" />
    <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
    <PackageReference Include="Spectre.Console" Version="0.48.0" />
  </ItemGroup>
</Project>
EOF

# Restore packages
echo "[2] Restoring packages..."
dotnet restore

# Download OpenCV Haar Cascade
echo "[3] Downloading OpenCV files..."
wget https://raw.githubusercontent.com/opencv/opencv/master/data/haarcascades/haarcascade_frontalface_default.xml

# Build project
echo "[4] Building project..."
dotnet build

echo "===================================="
echo "  INSTALLATION COMPLETE!            "
echo "  Run: dotnet run                   "
echo "===================================="