using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Chris82111.GitManager.GitWrapper.Updater.DotNetUpdates
{
    /// <summary>
    /// Contains information about a solution, including its file location
    /// and the projects associated with it.
    /// </summary>
    public sealed class SolutionInfo
    {
        /// <summary>
        /// Gets the name of the solution.
        /// </summary>
        public required string Name { get; init; }

        /// <summary>
        /// Gets the absolute path to the solution file (.sln or .slnx).
        /// </summary>
        public required string SolutionFilePath { get; init; }

        /// <summary>
        /// Gets the absolute path to the directory containing the solution file.
        /// </summary>
        public required string SolutionDirectory { get; init; }

        /// <summary>
        /// Gets the projects associated with the solution, indexed by project name.
        /// </summary>
        public required List<ProjectInfo> Projects { get; init; }


        /// <inheritdoc />
        public override string ToString() => Name;


        #region Creation

        public SolutionInfo()
        {
        }

        /// <summary>
        /// Initializes a new instance for the solution contained in the specified directory.
        /// </summary>
        /// <param name="solutionDirectory">The directory to search for a solution file.</param>
        /// <exception cref="ArgumentException">The directory path is null, empty, or consists only of whitespace.</exception>
        /// <exception cref="DirectoryNotFoundException">The specified directory does not exist.</exception>
        /// <exception cref="FileNotFoundException">No solution file was found in the specified directory, or a project listed in the solution could not be found.</exception>
        /// <exception cref="InvalidOperationException">Multiple solution files were found, the .NET CLI could not be started, or a .NET CLI command failed.</exception>
        [SetsRequiredMembers]
        public SolutionInfo(string solutionDirectory)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(solutionDirectory);

            solutionDirectory = Path.GetFullPath(solutionDirectory);

            if (!Directory.Exists(solutionDirectory))
            {
                throw new DirectoryNotFoundException(
                    $"Solution directory not found: {solutionDirectory}");
            }

            var solutionFiles = GetSolutionFiles(solutionDirectory);

            if (0 == solutionFiles.Length)
            {
                throw new FileNotFoundException(
                    $"No solution file found in '{solutionDirectory}'.");
            }

            if (1 < solutionFiles.Length)
            {
                throw new InvalidOperationException(
                    $"Multiple solution files found in '{solutionDirectory}'.");
            }

            var solutionPath = Path.GetFullPath(solutionFiles[0]);

            var projectPaths = GetProjectPaths(solutionPath, solutionDirectory);

            var projects = new List<ProjectInfo>(projectPaths.Count);

            foreach (var projectPath in projectPaths)
            {
                var fullProjectPath = Path.GetFullPath(
                    Path.IsPathRooted(projectPath)
                        ? projectPath
                        : Path.Combine(solutionDirectory, projectPath));

                var projectName = Path.GetFileNameWithoutExtension(fullProjectPath);

                var projectDirectory = Path.GetDirectoryName(fullProjectPath)!;

                var projectInfo = new ProjectInfo()
                {
                    Name = projectName,
                    ProjectFilePath = fullProjectPath,
                    ProjectDirectory = projectDirectory,
                    ContentDirectory = projectDirectory
                };

                projects.Add(projectInfo);
            }

            Name = Path.GetFileNameWithoutExtension(solutionPath);
            SolutionFilePath = solutionPath;
            SolutionDirectory = solutionDirectory;
            Projects = projects;
            
        }

        /// <summary>
        /// Creates a <see cref="SolutionInfo"/> for the solution in the specified directory.
        /// </summary>
        /// <param name="solutionDirectory">The directory to search for a solution file.</param>
        /// <returns>An initialized wrapper containing the solution and its project information.</returns>
        /// <exception cref="ArgumentException">The directory path is null, empty, or consists only of whitespace.</exception>
        /// <exception cref="DirectoryNotFoundException">The specified directory does not exist.</exception>
        /// <exception cref="FileNotFoundException">No solution file was found, or a project listed in the solution could not be found.</exception>
        /// <exception cref="InvalidOperationException">Multiple solution files were found, the .NET CLI could not be started, or a .NET CLI command failed.</exception>
        public static SolutionInfo Create(string solutionDirectory)
        {
            return new SolutionInfo(solutionDirectory);
        }

        /// <summary>
        /// Asynchronously creates a <see cref="SolutionInfo"/> for the specified solution directory.
        /// </summary>
        /// <param name="solutionDirectory">The directory containing the solution file.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the initialized package wrapper.</returns>
        /// <exception cref="ArgumentException">The solution directory is null, empty, or consists only of whitespace.</exception>
        /// <exception cref="DirectoryNotFoundException">The specified solution directory does not exist.</exception>
        /// <exception cref="FileNotFoundException">No solution file was found in the specified directory.</exception>
        /// <exception cref="InvalidOperationException">Multiple solution files were found in the specified directory.</exception>
        public static async Task<SolutionInfo> CreateAsync(
            string solutionDirectory,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(solutionDirectory);

            solutionDirectory = Path.GetFullPath(solutionDirectory);

            if (false == Directory.Exists(solutionDirectory))
            {
                throw new DirectoryNotFoundException(
                    $"Solution directory not found: {solutionDirectory}");
            }

            var solutionFiles = await GetSolutionFilesAsync(
                solutionDirectory,
                cancellationToken);

            if (0 == solutionFiles.Length)
            {
                throw new FileNotFoundException(
                    $"No solution file found in '{solutionDirectory}'.");
            }

            if (1 < solutionFiles.Length)
            {
                throw new InvalidOperationException(
                    $"Multiple solution files found in '{solutionDirectory}'.");
            }

            var solutionPath = Path.GetFullPath(solutionFiles[0]);

            var projectPaths = await GetProjectPathsAsync(
                solutionPath,
                solutionDirectory,
                cancellationToken);

            var projects = new List<ProjectInfo>(projectPaths.Count);

            foreach (var projectPath in projectPaths)
            {
                var fullProjectPath = Path.GetFullPath(
                    Path.IsPathRooted(projectPath)
                        ? projectPath
                        : Path.Combine(solutionDirectory, projectPath));

                var projectName = Path.GetFileNameWithoutExtension(fullProjectPath);

                var projectDirectory = Path.GetDirectoryName(fullProjectPath)!;

                var projectInfo = new ProjectInfo()
                {
                    Name = projectName,
                    ProjectFilePath = fullProjectPath,
                    ProjectDirectory = projectDirectory,
                    ContentDirectory = projectDirectory
                };

                projects.Add(projectInfo);
            }

            

            return new SolutionInfo()
            {
                Name = Path.GetFileNameWithoutExtension(solutionPath),
                SolutionFilePath = solutionPath,
                SolutionDirectory = solutionDirectory,
                Projects = projects
            };
        }

        #endregion

        /// <inheritdoc cref="IsSolutionOutdatedAsync(SolutionInfo, CancellationToken)"/>
        public async Task<bool> IsOutdatedAsync(
            CancellationToken cancellationToken = default)
        {
            return await IsSolutionOutdatedAsync(this, cancellationToken);
        }

        /// <inheritdoc cref="UpdateSolutionAsync(SolutionInfo, CancellationToken)"/>
        public async Task UpdateAsync(
            CancellationToken cancellationToken = default)
        {
            await UpdateSolutionAsync(this, cancellationToken);
        }

        #region Static

        /// <summary>
        /// Determines whether any project in the solution contains outdated NuGet packages
        /// using a single .NET CLI command.
        /// </summary>
        /// <param name="solution">The solution whose NuGet packages should be checked.</param>
        /// <param name="cancellationToken">
        /// A token to cancel the operation.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if at least one project contains outdated packages;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        public static async Task<bool> IsSolutionOutdatedAsync(
            SolutionInfo solution,
            CancellationToken cancellationToken = default)
        {
            var result = await DotNetCli.RunAsync(
                new string[] { "package", "list", "--project", solution.SolutionFilePath, "--outdated", "--format", "json", "--output-version", "1" },
                solution.SolutionDirectory,
                cancellationToken);

            if (result.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    $"The .NET CLI command failed with exit code {result.ExitCode}."
                    + Environment.NewLine
                    + result.StandardError
                    + Environment.NewLine
                    + result.StandardOutput);
            }

            string output = result.StandardOutput;

            // The CLI can emit informational output before the JSON.
            int jsonStart = output.IndexOf('{');
            int jsonEnd = output.LastIndexOf('}');

            if (jsonStart < 0 || jsonEnd < jsonStart)
            {
                throw new InvalidOperationException(
                    "Could not read the package information for the solution.");
            }

            using JsonDocument document = JsonDocument.Parse(
                output[jsonStart..(jsonEnd + 1)]);

            return DotNetCli.ContainsOutdatedPackage(document.RootElement);
        }

        /// <summary>
        /// Updates all NuGet packages in all projects in the solution.
        /// </summary>
        /// <param name="solution">The solution whose NuGet packages should be checked.</param>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        public static async Task UpdateSolutionAsync(
            SolutionInfo solution,
            CancellationToken cancellationToken = default)
        {
            var result = await DotNetCli.RunAsync(
                new string[] { "package", "update", "--project", solution.SolutionDirectory },
                solution.SolutionDirectory,
                cancellationToken);

            if (false == (0 == result.ExitCode || 2 == result.ExitCode))
            {
                throw new InvalidOperationException(
                    $"The .NET CLI command failed with exit code {result.ExitCode}."
                    + Environment.NewLine
                    + result.StandardError
                    + Environment.NewLine
                    + result.StandardOutput);
            }
        }

        #endregion

        #region Private Constructor Helpers

        /// <summary>
        /// Gets all solution files (.sln and .slnx) in the specified directory.
        /// </summary>
        /// <param name="solutionDirectory">The directory to search for solution files.</param>
        /// <returns>An array containing the full paths of the discovered solution files.</returns>
        private static string[] GetSolutionFiles(string solutionDirectory)
        {
            return Directory
                .EnumerateFiles(solutionDirectory)
                .Where(path =>
                {
                    string extension = Path.GetExtension(path);

                    return extension.Equals(".sln", StringComparison.OrdinalIgnoreCase) ||
                           extension.Equals(".slnx", StringComparison.OrdinalIgnoreCase);
                })
                .ToArray();
        }

        /// <summary>
        /// Asynchronously gets all solution files (.sln and .slnx) in the specified directory.
        /// </summary>
        /// <param name="solutionDirectory">The directory to search for solution files.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the full paths of the discovered solution files.</returns>
        private static async Task<string[]> GetSolutionFilesAsync(
            string solutionDirectory,
            CancellationToken cancellationToken = default)
        {
            List<string> solutionFiles = [];

            await Task.Run(() =>
            {
                foreach (string path in Directory.EnumerateFiles(solutionDirectory))
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    string extension = Path.GetExtension(path);

                    if (extension.Equals(".sln", StringComparison.OrdinalIgnoreCase) ||
                        extension.Equals(".slnx", StringComparison.OrdinalIgnoreCase))
                    {
                        solutionFiles.Add(path);
                    }
                }
            }, cancellationToken);

            return solutionFiles.ToArray();
        }

        /// <summary>
        /// Retrieves the paths of all supported project files listed in the specified solution.
        /// </summary>
        /// <param name="solutionPath">The full path to the solution file.</param>
        /// <param name="solutionDirectory">The directory used as the working directory for the .NET CLI.</param>
        /// <returns>A list containing the full paths of the projects in the solution.</returns>
        /// <exception cref="FileNotFoundException">A project listed in the solution does not exist.</exception>
        /// <exception cref="InvalidOperationException">The .NET CLI could not be started or the command failed.</exception>
        private static List<string> GetProjectPaths(string solutionPath, string solutionDirectory)
        {
            var result = DotNetCli.Run(
                new string[] { "sln", solutionPath, "list" },
                solutionDirectory);

            if (result.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    $"The .NET CLI command failed with exit code {result.ExitCode}."
                    + Environment.NewLine
                    + result.StandardError
                    + Environment.NewLine
                    + result.StandardOutput);
            }

            string output = result.StandardOutput;

            var projectNames = output.Split(['\r', '\n'],
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

            var projects = new List<string>();

            foreach (string line in projectNames)
            {
                string extension = Path.GetExtension(line);

                if (false == extension.Equals(".csproj", StringComparison.OrdinalIgnoreCase) &&
                    false == extension.Equals(".fsproj", StringComparison.OrdinalIgnoreCase) &&
                    false == extension.Equals(".vbproj", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string projectPath = Path.GetFullPath(Path.Combine(solutionDirectory, line));

                if (false == File.Exists(projectPath))
                {
                    throw new FileNotFoundException($"Project file not found: {projectPath}", projectPath);
                }

                projects.Add(projectPath);
            }

            return projects;
        }

        /// <summary>
        /// Asynchronously retrieves the paths of all supported project files listed in the solution.
        /// </summary>
        /// <param name="solutionPath">The full path to the solution file.</param>
        /// <param name="solutionDirectory">The directory used as the working directory for the .NET CLI.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the full paths of the projects in the solution.</returns>
        /// <exception cref="FileNotFoundException">A project listed in the solution does not exist.</exception>
        /// <exception cref="InvalidOperationException">The .NET CLI could not be started or the command failed.</exception>
        /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
        private static async Task<List<string>> GetProjectPathsAsync(
            string solutionPath,
            string solutionDirectory,
            CancellationToken cancellationToken = default)
        {
            var result = await DotNetCli.RunAsync(
                    new string[] { "sln", solutionPath, "list" },
                    solutionDirectory,
                    cancellationToken);

            if (result.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    $"The .NET CLI command failed with exit code {result.ExitCode}."
                    + Environment.NewLine
                    + result.StandardError
                    + Environment.NewLine
                    + result.StandardOutput);
            }

            string output = result.StandardOutput;

            var projectNames = output.Split(
                ['\r', '\n'],
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

            var projects = new List<string>();

            foreach (string line in projectNames)
            {
                string extension = Path.GetExtension(line);

                if (false == extension.Equals(".csproj", StringComparison.OrdinalIgnoreCase) &&
                    false == extension.Equals(".fsproj", StringComparison.OrdinalIgnoreCase) &&
                    false == extension.Equals(".vbproj", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string projectPath = Path.GetFullPath(
                    Path.Combine(solutionDirectory, line));

                if (false == File.Exists(projectPath))
                {
                    throw new FileNotFoundException(
                        $"Project file not found: {projectPath}",
                        projectPath);
                }

                projects.Add(projectPath);
            }

            return projects;
        }

        #endregion
    }
}
