# GitWrapper.Updater

**GitWrapper.Updater** is a console application developed specifically to maintain
and update the [GitManager](https://github.com/Chris82111/GitManager) solution.
Its primary responsibility is to check for and apply updates to the NuGet packages
and external dependencies used by the solution.

The application builds upon reusable functionality provided by the **GitHosting**
project and the repository information abstractions. These allow available software
versions to be retrieved from different sources without coupling the updater to
a particular hosting provider or download location. The actual update process,
including the handling of project dependencies and version changes, remains
specific to GitWrapper.Updater.

Whenever changes are made to an individual project, its patch version is automatically
incremented. This ensures that modifications to the solution are reflected in
the corresponding project versions.

GitWrapper.Updater is deliberately not designed as a general-purpose or universally
reusable update tool. Its implementation and workflow are tailored to the structure
and requirements of the GitManager solution.

In addition to providing a convenient way to maintain the solution locally,
the application is intended to serve as the foundation for GitHub Action.
This will allow the update process to be automated as part of the project's
development workflow.

## Parameters

The application must be started with exactly one of the following three parameters.

The parameter does not need to be provided in full. However, it must contain
enough characters to uniquely identify the requested command.

### Help

Displays the help text.

- **Exit code:** `0` – Help text was displayed.

### Check

Checks whether an update is required.

- **Exit code:** `0` – No update is required.
- **Exit code:** `1` – An update is necessary.

### Update

Updates outdated NuGet packages and dependencies.

- **Exit code:** `0` – No update was necessary.
- **Exit code:** `1` – An update was performed.

### Invalid parameter

If the provided parameter does not uniquely identify one of the supported commands,
the application exits with code `-1`.

Run a command from the repository root with:

```shell
dotnet run --project GitWrapper.Updater/GitWrapper.Updater.csproj -- check
dotnet run --project GitWrapper.Updater/GitWrapper.Updater.csproj -- update
```
