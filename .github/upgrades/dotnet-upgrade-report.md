# .NET 8 Upgrade Report

## Project target framework modifications

| Project name                                   | Old Target Framework    | New Target Framework         | Commits                   |
|:-----------------------------------------------|:-----------------------:|:----------------------------:|---------------------------|
| WebApi.csproj                                  |   net6.0                | net8.0                       | db7f6522                  |

## NuGet Packages

| Package Name                                | Old Version | New Version | Commit Id                                 |
|:--------------------------------------------|:-----------:|:-----------:|-------------------------------------------|
| Microsoft.EntityFrameworkCore.SqlServer    |   7.0.2     |  8.0.20     | 99ee29ee                                  |
| EFCore.NamingConventions                    |   7.0.2     |  9.0.0      | 3e830b14                                  |

## All commits

| Commit ID              | Description                                |
|:-----------------------|:-------------------------------------------|
| bbc327ae               | Commit upgrade plan                        |
| 3e830b14               | Upgrade EFCore.NamingConventions to v9.0.0|
| db7f6522               | Upgrade WebApi.csproj to .NET 8.0         |
| 99ee29ee               | Update EF Core SQL Server to v8.0.20      |

## Project feature upgrades

### WebApi.csproj

Here is what changed for the project during upgrade:

- **Target Framework**: Successfully upgraded from .NET 6.0 to .NET 8.0, enabling access to the latest runtime features and performance improvements
- **Entity Framework Core**: Updated Microsoft.EntityFrameworkCore.SqlServer from version 7.0.2 to 8.0.20 for improved performance and latest features
- **Naming Conventions**: Updated EFCore.NamingConventions package from 7.0.2 to 9.0.0 to resolve version conflicts and incorporate latest bug fixes

## Next steps

- Test your application thoroughly to ensure all functionality works correctly with .NET 8
- Consider updating any remaining NuGet packages to their latest .NET 8 compatible versions
- Review and update your CI/CD pipeline to use .NET 8 SDK
- Update your deployment configuration to target .NET 8 runtime