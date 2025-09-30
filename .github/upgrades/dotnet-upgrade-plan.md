# .NET 8 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8 upgrade.
3. Upgrade WebApi.csproj to .NET 8

## Settings

This section contains settings and data used by execution steps.

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version update in projects that reference them.

| Package Name                           | Current Version | New Version | Description                      |
|:---------------------------------------|:---------------:|:-----------:|:---------------------------------|
| Microsoft.EntityFrameworkCore.SqlServer | 7.0.2         | 8.0.20      | Recommended for .NET 8          |

### Project upgrade details

This section contains details about each project upgrade and modifications that need to be done in the project.

#### WebApi.csproj modifications

Project properties changes:
- Target framework should be changed from `net6.0` to `net8.0`

NuGet packages changes:
- Microsoft.EntityFrameworkCore.SqlServer should be updated from `7.0.2` to `8.0.20` (*recommended for .NET 8*)