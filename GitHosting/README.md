# GitHosting

**GitHosting** is a .NET library that provides a unified interface for identifying
Git hosting providers and interacting with their repositories.
It simplifies repository identification, hosting provider detection, and access to
hosting-specific features such as releases and repository information.

The project is part of [GitManager](https://github.com/Chris82111/GitManager),
a cross-platform Git integration solution for Linux and Windows. GitHosting is
designed as a separate, reusable component that can also be integrated into
other .NET applications independently.

## Supported Providers

Currently supported Git hosting providers:

- GitHub ([github.com](https://github.com/))

Additional providers may be supported in future releases.

## Integration

Integration is available through NuGet.org or by cloning the repository,
allowing flexible use as a direct package reference or through your own
local NuGet package feed.
