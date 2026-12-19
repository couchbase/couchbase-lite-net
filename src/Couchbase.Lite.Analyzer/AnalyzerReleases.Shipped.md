; Shipped analyzer releases
; https://github.com/dotnet/roslyn/blob/main/src/RoslynAnalyzers/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

## Release 3.4.0

### New Rules

| Rule ID | Category | Severity | Notes                                                                                                      |
|---------|----------|----------|------------------------------------------------------------------------------------------------------------|
| CBL0001 | Usage    | Error    | Enforces the minimum MAUI target since NuGet is incapable of distinguishing between .NET 8 desktop and MAUI |
