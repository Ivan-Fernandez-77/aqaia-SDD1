$ErrorActionPreference = "Stop"

dotnet restore EventPass.slnx
dotnet build EventPass.slnx --no-restore
