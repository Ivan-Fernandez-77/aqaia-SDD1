$ErrorActionPreference = "Stop"

dotnet restore EventPass.slnx
dotnet build EventPass.slnx --no-restore
dotnet test EventPass.slnx --no-build
dotnet format EventPass.slnx --verify-no-changes
