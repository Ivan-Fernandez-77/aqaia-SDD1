$ErrorActionPreference = "Stop"

dotnet list EventPass.slnx package --vulnerable --include-transitive
exit $LASTEXITCODE
