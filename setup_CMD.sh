# Create new web API project
dotnet new webapi -n University.API
cd University.API

# Add EF Core packages
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools

# For design-time tools (migrations)
dotnet add package Microsoft.EntityFrameworkCore.Design