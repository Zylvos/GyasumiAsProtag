# Set Working Directory
Split-Path $MyInvocation.MyCommand.Path | Push-Location
[Environment]::CurrentDirectory = $PWD

Remove-Item "$env:RELOADEDIIMODS/GyasumiProtag/*" -Force -Recurse
dotnet publish "./GyasumiProtag.csproj" -c Release -o "$env:RELOADEDIIMODS/GyasumiProtag" /p:OutputPath="./bin/Release" /p:ReloadedILLink="true"

# Restore Working Directory
Pop-Location