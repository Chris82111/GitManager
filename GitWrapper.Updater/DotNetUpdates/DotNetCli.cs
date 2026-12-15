using System.Diagnostics;
using System.Text.Json;

namespace Chris82111.GitManager.GitWrapper.Updater.DotNetUpdates
{
    /// <summary>
    /// Provides helper methods for executing .NET CLI commands.
    /// </summary>
    public static class DotNetCli
    {
        /// <summary>
        /// Executes a .NET CLI command and returns its standard output.
        /// </summary>
        /// <summary>
        /// Executes a .NET CLI command asynchronously and returns its standard output.
        /// </summary>
        /// <param name="arguments">The arguments to pass to the <c>dotnet</c> executable.</param>
        /// <param name="workingDirectory">The working directory for the process.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the command's result</returns>
        /// <exception cref="InvalidOperationException">The .NET CLI process could not be started or the command returned a non-zero exit code.</exception>
        /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
        public static async Task<ProcessResultsDto> RunAsync(
             string[] arguments,
             string workingDirectory = "",
             CancellationToken cancellationToken = default)
        {
            ProcessStartInfo startInfo = new()
            {
                FileName = "dotnet",
                WorkingDirectory = workingDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            foreach (string argument in arguments)
            {
                startInfo.ArgumentList.Add(argument);
            }

            using Process process = new()
            {
                StartInfo = startInfo
            };

            if (false == process.Start())
            {
                throw new InvalidOperationException("Could not start the .NET CLI.");
            }

            Task<string> outputTask = process.StandardOutput.ReadToEndAsync();
            Task<string> errorTask = process.StandardError.ReadToEndAsync();

            try
            {
                await process.WaitForExitAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                if (!process.HasExited)
                {
                    try
                    {
                        process.Kill(entireProcessTree: true);
                    }
                    catch (InvalidOperationException)
                    {
                        // The process has already exited.
                    }
                }

                await process.WaitForExitAsync();

                await Task.WhenAll(outputTask, errorTask);

                throw;
            }

            await Task.WhenAll(outputTask, errorTask);

            string output = await outputTask;
            string error = await errorTask;

            return new ProcessResultsDto()
            {
                StandardOutput = output,
                StandardError = error,
                ExitCode = process.ExitCode
            };
        }

        /// <summary>
        /// Executes a .NET CLI command synchronously and returns its standard output.
        /// </summary>
        /// <param name="arguments">The arguments to pass to the <c>dotnet</c> executable.</param>
        /// <param name="workingDirectory">The working directory for the process.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The command's result.</returns>
        /// <exception cref="InvalidOperationException">The .NET CLI process could not be started or the command returned a non-zero exit code.</exception>
        /// <exception cref="OperationCanceledException">The operation was canceled.</exception>
        public static ProcessResultsDto Run(
            string[] arguments,
            string workingDirectory = "",
            CancellationToken cancellationToken = default)
        {
            ProcessStartInfo startInfo = new()
            {
                FileName = "dotnet",
                WorkingDirectory = workingDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            foreach (string argument in arguments)
            {
                startInfo.ArgumentList.Add(argument);
            }

            using Process process = new()
            {
                StartInfo = startInfo
            };

            if (false == process.Start())
            {
                throw new InvalidOperationException("Could not start the .NET CLI.");
            }

            Task<string> outputTask = process.StandardOutput.ReadToEndAsync();
            Task<string> errorTask = process.StandardError.ReadToEndAsync();

            try
            {
                process.WaitForExitAsync(cancellationToken).GetAwaiter().GetResult();
            }
            catch (OperationCanceledException)
            {
                if (!process.HasExited)
                {
                    try
                    {
                        process.Kill(entireProcessTree: true);
                    }
                    catch (InvalidOperationException)
                    {
                        // The process has already exited.
                    }
                }

                process.WaitForExit();

                Task.WhenAll(outputTask, errorTask).GetAwaiter().GetResult();

                throw;
            }

            Task.WhenAll(outputTask, errorTask).GetAwaiter().GetResult();

            string output = outputTask.GetAwaiter().GetResult();
            string error = errorTask.GetAwaiter().GetResult();

            return new ProcessResultsDto()
            {
                StandardOutput = output,
                StandardError = error,
                ExitCode = process.ExitCode
            };
        }

        
        /// <summary>
        ///         Determines whether the specified JSON element contains any outdated packages
        /// <br/>   by comparing their resolved versions with their latest available versions.
        /// </summary>
        /// <param name="element">The JSON element to inspect recursively for outdated packages.</param>
        /// <returns>
        /// <see langword="true"/> if at least one package has a resolved version that differs
        /// from its latest available version; otherwise, <see langword="false"/>.
        /// </returns>
        public static bool ContainsOutdatedPackage(JsonElement element)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                string? resolvedVersion = null;
                string? latestVersion = null;

                foreach (JsonProperty property in element.EnumerateObject())
                {
                    if (property.Name.Equals(
                        "resolvedVersion",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        resolvedVersion = property.Value.GetString();
                    }
                    else if (property.Name.Equals(
                        "latestVersion",
                        StringComparison.OrdinalIgnoreCase) ||
                        property.Name.Equals(
                            "latest",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        latestVersion = property.Value.GetString();
                    }
                }

                if (!string.IsNullOrEmpty(resolvedVersion) &&
                    !string.IsNullOrEmpty(latestVersion) &&
                    !string.Equals(
                        resolvedVersion,
                        latestVersion,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                foreach (JsonProperty property in element.EnumerateObject())
                {
                    if (ContainsOutdatedPackage(property.Value))
                    {
                        return true;
                    }
                }
            }
            else if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement item in element.EnumerateArray())
                {
                    if (ContainsOutdatedPackage(item))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
