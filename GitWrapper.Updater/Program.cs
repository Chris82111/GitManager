using Chris82111.GitManager.GitHosting;
using Chris82111.GitManager.GitHosting.Repositories;
using Chris82111.GitManager.GitHosting.Versioning;
using Chris82111.GitManager.GitWrapper.Updater.DotNetUpdates;
using Chris82111.GitManager.GitWrapper.Updater.FilesChanges;
using System.Text.RegularExpressions;

namespace Chris82111.GitManager.GitWrapper.Updater
{
    internal class Program
    {
        private static readonly string[] _commands =
        [
            "Help",
            "Check",
            "Update",
            "GitHubTokenEnvName"
        ];

        private static readonly string[] _commandsLower = _commands.ToList().Select(s => s.ToLower()).ToArray();

        private static readonly string _commandConcat = ((Func<string[], string>)(arguments =>
        {
            if (0 == arguments.Length)
            {
                return string.Empty;
            }

            if (1 == arguments.Length)
            {
                return $"\"{arguments[0]}\"";
            }

            return $"{string.Join(", ", arguments[..^1].Select(x => $"\"{x}\""))}, or \"{arguments[^1]}\"";

        }))(_commands);

        private static HttpClient _httpClient = null!;

        private static string? _token = null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        /// <returns>
        ///         -1: error
        /// <br/>    0: Help:   Showed help text
        /// <br/>    0: Check:  No update is required
        /// <br/>    0: Update: An update was not necessary
        /// <br/>    1: Check:  An update is necessary
        /// <br/>    1: Update: An update was performed
        /// </returns>
        static async Task<int> Main(string[] args)
        {

            //#warning Used for debugging
            //var c = GitRepositoryFactory.Create(
            //    GitRepository.GetStandardHttpClient(),
            //    "https://github.com/Chris82111/GitManage",
            //    GitHostingType.Auto,
            //    GitRepository.GetEnvironmentVariable("GITHUB_TOKEN"))
            //    as GitRepositoryGitHub;
            //
            //var dto = await c.GetStatus();
            //
            //Console.WriteLine($"Status Authenticated: {dto.Authenticated}");
            //Console.WriteLine($"Status Limit: {dto.Limit?.ToString() ?? "x"}");
            //Console.WriteLine($"Status Remaining: {dto.Remaining?.ToString() ?? "x"}");
            //Console.WriteLine($"Status Reset: {dto.Reset?.ToString() ?? "x"}");
            //Console.WriteLine($"Status Wait: {dto.Wait?.ToString() ?? "x"}");
            //Console.WriteLine($"Status Retry: {dto.Retry?.ToString() ?? "x"}");
            //Console.WriteLine($"Status Response: {dto.Response?.ToString() ?? "x"}");

            //#warning Used for debugging
            //args = ["c", "g", "GITHUB_TOKEN"];

            int result = -1;

            if (0 == args.Length)
            {
                Console.WriteLine($"Use {_commandConcat}");
                return -1;
            }

            if (3 < args.Length)
            {
                Console.WriteLine($"Use one of {_commandConcat}");
                return -1;
            }

            string selectedCommand = string.Empty;
            string envVarName = string.Empty;
            for(int i = 0; i < args.Length; i++)
            {
                var command = GetCommands(args[i]);

                if (0 == command.Length)
                {
                    Console.WriteLine("Unknown command");
                    return -1;
                }

                if (1 < command.Length)
                {
                    Console.WriteLine("ambiguous command");
                    return -1;
                }

                if (new[] { "help", "check", "update" }.Contains(command[0]))
                {
                    selectedCommand = command[0];
                }

                if ("githubtokenenvname" == command[0])
                {
                    i++;
                    if (i >= args.Length)
                    {
                        Console.WriteLine("Missing name of GitHub Token Environment name.");
                        return -1;
                    }
                    envVarName = args[i];
                }
            }

            _httpClient = GitRepository.GetStandardHttpClient();

            _token = GitRepository.GetEnvironmentVariable(envVarName);

            if (false == string.IsNullOrWhiteSpace(envVarName) && string.IsNullOrWhiteSpace(_token))
            {
                Console.WriteLine("Token could not be read.");
                return -1;
            }

            if (string.IsNullOrWhiteSpace(_token))
            {
                Console.WriteLine($"No authorization is used.");
            }

            switch (selectedCommand)
            {
                case "help":
                    Console.WriteLine($"Use one of {_commandConcat}");
                    result = 0;
                    break;

                case "check":
                    Console.WriteLine("Check");
                    if (await UpdateDependenciesAsync(dryRun: true))
                    {
                        Console.WriteLine("An update is necessary.");
                        result = 1;
                    }
                    else
                    {
                        Console.WriteLine("No update is required.");
                        result = 0;
                    }
                    break;

                case "update":
                    if (await UpdateDependenciesAsync(dryRun: false))
                    {
                        Console.WriteLine("An update was performed.");
                        result = 1;
                    }
                    else
                    {
                        Console.WriteLine("An update was not necessary.");
                        result = 0;
                    }
                    break;

                default:
                    Console.WriteLine("Command not implemented.");
                    return -1;
            }

            return result;
        }

        private static readonly Lazy<SolutionInfo> _lazySolutionInfo = new(
            () => SolutionInfo.Create(
                Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../"))));

        private static SolutionInfo _solution => _lazySolutionInfo.Value;

        private static async Task<bool> UpdateDependenciesAsync(bool dryRun = false)
        {
            bool result = false;
            ListVersion version;

            var coreUpdate = false; // uses: -
            var linuxUpdate = false; // uses: core
            var windowsUpdate = false; // uses: core
            var anyUpdate = false; // uses: linux and windows
            var testUpdate = false; // uses: any

            var gitHostingUpdate = false; // uses: -
            var updaterUpdate = false; // uses: gitHosting

            var updateOrder = new List<string>
            {
                "GitHosting",
                "GitWrapper.Core",
                "GitWrapper.Static.LinuxX64",
                "GitWrapper.Static.WindowsX64",
                "GitWrapper.Static.Any",
                "GitWrapper.Tests",
                "GitWrapper.Updater",
            };

            var order = updateOrder
                .Select((name, index) => (name, index))
                .ToDictionary(x => x.name, x => x.index);

            if (_solution.Projects.Any(project => !order.ContainsKey(project.Name)))
            {
                throw new InvalidOperationException("A project is missing from the update order.");
            }

            var projects = _solution.Projects
                .OrderBy(project => order[project.Name])
                .ToList();

            foreach (var project in projects)
            {
                switch (project.ToString())
                {
                    case "GitHosting":
                        WriteLine($"Project: {project}");
                        if (await project.IsOutdatedAsync())
                        {
                            WriteLine($"  NuGet outdated");
                            gitHostingUpdate = true;
                            if (false == dryRun)
                            {
                                await project.UpdateAsync();
                            }
                        }
                        version = project.GetVersion();
                        if (gitHostingUpdate && false == dryRun)
                        {
                            gitHostingUpdate = true;
                            version.Numbers[^1] += 1;
                            project.SetVersion(version);
                        }
                        WriteLine($"  Version now {version}");
                        result = result || gitHostingUpdate;
                        break;

                    case "GitWrapper.Core":
                        WriteLine($"Project: {project}");
                        if (await project.IsOutdatedAsync())
                        {
                            WriteLine($"  NuGet outdated");
                            coreUpdate = true;
                            if (false == dryRun)
                            {
                                await project.UpdateAsync();
                            }
                        }
                        version = project.GetVersion();
                        if (coreUpdate && false == dryRun)
                        {
                            coreUpdate = true;
                            version.Numbers[^1] += 1;
                            project.SetVersion(version);
                        }
                        WriteLine($"  Version now {version}");
                        result = result || coreUpdate;
                        break;

                    case "GitWrapper.Static.LinuxX64":
                        WriteLine($"Project: {project}");
                        if (await project.IsOutdatedAsync())
                        {
                            WriteLine($"  NuGet outdated");
                            linuxUpdate = true;
                            if (false == dryRun)
                            {
                                await project.UpdateAsync();
                            }
                        }

                        var dockerfile = new FileInfo(Path.Combine(
                            _solution.SolutionDirectory,
                            "GitWrapper.Static.LinuxX64",
                            "Lib",
                            "Dockerfile"));

                        var file = new FileUpdater(dockerfile.FullName);

                        var dependencies = new List<FileEditor>(5);

                        dependencies.Add(new FileEditor(
                            _httpClient,
                            "zlib",
                            file,
                            lineFilterUrl: new Regex(@"\s*(?i:ENV)\s*zlibUrl\s*=\s*""([^""]*)""\s*"),
                            lineFilterHash: new Regex(@"\s*(?i:ENV)\s*zlibSha256\s*=\s*""([^""]*)""\s*"),
                            versionFilter: new Regex(@".*zlib-(\d+)\.(\d+)(?:\.(\d+))?(?:\.(\d+))?\.tar\.gz$"),
                            repositoryUrl: @"https://github.com/madler/zlib",
                            _token));

                        dependencies.Add(new FileEditor(
                            _httpClient,
                            "openSsl",
                            file,
                            lineFilterUrl: new Regex(@"\s*(?i:ENV)\s*openSslUrl\s*=\s*""([^""]*)""\s*"),
                            lineFilterHash: new Regex(@"\s*(?i:ENV)\s*openSslSha256\s*=\s*""([^""]*)""\s*"),
                            versionFilter: new Regex(@".*openssl-(\d+)\.(\d+)(?:\.(\d+))?(?:\.(\d+))?\.tar\.gz$"),
                            repositoryUrl: @"https://github.com/openssl/openssl",
                            _token));

                        dependencies.Add(new FileEditor(
                            _httpClient,
                            "libpsl",
                            file,
                            lineFilterUrl: new Regex(@"\s*(?i:ENV)\s*libpslUrl\s*=\s*""([^""]*)""\s*"),
                            lineFilterHash: new Regex(@"\s*(?i:ENV)\s*libpslSha256\s*=\s*""([^""]*)""\s*"),
                            versionFilter: new Regex(@".*libpsl-(\d+)\.(\d+)(?:\.(\d+))?(?:\.(\d+))?\.tar\.gz$"),
                            repositoryUrl: @"https://github.com/rockdaboot/libpsl",
                            _token));

                        dependencies.Add(new FileEditor(
                            _httpClient,
                            "libcurl",
                            file,
                            lineFilterUrl: new Regex(@"\s*(?i:ENV)\s*libcurlUrl\s*=\s*""([^""]*)""\s*"),
                            lineFilterHash: new Regex(@"\s*(?i:ENV)\s*libcurlSha256\s*=\s*""([^""]*)""\s*"),
                            versionFilter: new Regex(@".*curl-(\d+)\.(\d+)(?:\.(\d+))?(?:\.(\d+))?\.tar\.gz$"),
                            repositoryUrl: @"https://github.com/curl/curl",
                            _token));


                        var gitLineFilterUrl = new Regex(@"\s*(?i:ENV)\s*gitUrl\s*=\s*""([^""]*)""\s*");
                        var gitLineFilterHash = new Regex(@"\s*(?i:ENV)\s*gitSign\s*=\s*""([^""]*)""\s*");
                        var gitVersionFilter = new Regex(@"^.*git-(\d+)\.(\d+)(?:\.(\d+))?(?:\.(\d+))?\.tar\.gz$");

                        int indexGitArchive = -1;
                        int indexGitSign = -1;

                        string[] gitLineUrl = new string[3];
                        string[] gitLineHash = new string[3];

                        var gitSource = new GitSourceRepositoryInfo(
                            _httpClient,
                            loadVersionLogic: async (source) =>
                            {
                                indexGitArchive = FileEditor.Index(file.Lines, gitLineFilterUrl);
                                indexGitSign = FileEditor.Index(file.Lines, gitLineFilterHash);

                                var match = gitLineFilterUrl.Match(file.Lines[indexGitArchive]);
                                var group = match.Groups[1];

                                gitLineUrl[0] = file.Lines[indexGitArchive][..group.Index];
                                gitLineUrl[1] = group.Value;
                                gitLineUrl[2] = file.Lines[indexGitArchive][(group.Index + group.Length)..];

                                match = gitLineFilterHash.Match(file.Lines[indexGitSign]);
                                group = match.Groups[1];

                                gitLineHash[0] = file.Lines[indexGitSign][..group.Index];
                                gitLineHash[1] = group.Value;
                                gitLineHash[2] = file.Lines[indexGitSign][(group.Index + group.Length)..];

                                return new ListVersion(Path.GetFileName(gitLineUrl[1]), gitVersionFilter);
                            },
                            upgradeLogic: async (source) =>
                            {
                                var collection = (await source.GetVersionsAsync()).Cast<GitSourceRepositoryInfo.GitSourceInfo>().ToList();

                                gitLineUrl[1] = collection[0].ArchiveLink;
                                file.Lines[indexGitArchive] = $"{gitLineUrl[0]}{gitLineUrl[1]}{gitLineUrl[2]}";

                                gitLineHash[1] = collection[0].SignLink;
                                file.Lines[indexGitSign] = $"{gitLineHash[0]}{gitLineHash[1]}{gitLineHash[2]}";
                            });

                        dependencies.ForEach(dep =>
                        {
                            if (dep.Update(dryRun))
                            {
                                WriteLine($"  Dependency '{dep.Name}' outdated");
                                linuxUpdate = true;
                            }
                        });

                        if (await gitSource.Upgrade(dryRun))
                        {
                            WriteLine($"  Dependency '{gitSource.Name}' outdated");
                            linuxUpdate = true;
                        }

                        if (linuxUpdate)
                        {
                            file.Save(dryRun);
                        }

                        version = project.GetVersion();
                        if ((coreUpdate || linuxUpdate) && false == dryRun)
                        {
                            linuxUpdate = true;
                            version.Numbers[^1] += 1;
                            project.SetVersion(version);
                        }
                        WriteLine($"  Version now {version}");
                        result = result || linuxUpdate;
                        break;

                    case "GitWrapper.Static.WindowsX64":
                        WriteLine($"Project: {project}");
                        if (await project.IsOutdatedAsync())
                        {
                            WriteLine($"  NuGet outdated");
                            windowsUpdate = true;
                            if (false == dryRun)
                            {
                                await project.UpdateAsync();
                            }
                        }

                        var xml = new XmlFileUpdater(
                            _httpClient,
                            Path.Combine(
                                _solution.SolutionDirectory,
                                "GitWrapper.Static.WindowsX64",
                                "Lib",
                                "GitWindows.props"),
                            new Regex(@".*MinGit-(\d+)\.(\d+)\.(\d+)\.?(\d+)?-64-bit\.zip$"),
                            @"https://github.com/git-for-windows/git",
                            _token);

                        if (xml.Update(dryRun))
                        {
                            WriteLine($"  Dependency 'GitForWindows' outdated");
                            windowsUpdate = true;
                        }

                        version = project.GetVersion();
                        if ((coreUpdate || windowsUpdate) && false == dryRun)
                        {
                            windowsUpdate = true;
                            version.Numbers[^1] += 1;
                            project.SetVersion(version);
                        }
                        WriteLine($"  Version now {version}");
                        result = result || windowsUpdate;
                        break;

                    case "GitWrapper.Static.Any":
                        WriteLine($"Project: {project}");
                        if (await project.IsOutdatedAsync())
                        {
                            WriteLine($"  NuGet outdated");
                            anyUpdate = true;
                            if (false == dryRun)
                            {
                                await project.UpdateAsync();
                            }
                        }
                        version = project.GetVersion();
                        if ((linuxUpdate || windowsUpdate || anyUpdate) && false == dryRun)
                        {
                            anyUpdate = true;
                            version.Numbers[^1] += 1;
                            project.SetVersion(version);
                        }
                        WriteLine($"  Version now {version}");
                        result = result || anyUpdate;
                        break;

                    case "GitWrapper.Tests":
                        WriteLine($"Project: {project}");
                        if (await project.IsOutdatedAsync())
                        {
                            WriteLine($"  NuGet outdated");
                            testUpdate = true;
                            if (false == dryRun)
                            {
                                await project.UpdateAsync();
                            }
                        }
                        version = project.GetVersion();
                        if ((anyUpdate || testUpdate) && false == dryRun)
                        {
                            testUpdate = true;
                            version.Numbers[^1] += 1;
                            project.SetVersion(version);
                        }
                        WriteLine($"  Version now {version}");
                        result = result || testUpdate;
                        break;

                    case "GitWrapper.Updater":
                        WriteLine($"Project: {project}");
                        if (await project.IsOutdatedAsync())
                        {
                            WriteLine($"  NuGet outdated");
                            updaterUpdate = true;
                            if (false == dryRun)
                            {
                                await project.UpdateAsync();
                            }
                        }
                        version = project.GetVersion();
                        if ((gitHostingUpdate || updaterUpdate) && false == dryRun)
                        {
                            updaterUpdate = true;
                            version.Numbers[^1] += 1;
                            project.SetVersion(version);
                        }
                        WriteLine($"  Version now {version}");
                        result = result || updaterUpdate;
                        break;

                    default:
                        throw new Exception($"Project '{project}' not supported");
                }
            }

            return result;
        }

        private static string[] GetCommands(string argument)
        {
            // Exact match takes priority.
            string? exactMatch = _commandsLower.FirstOrDefault(
                command => string.Equals(command, argument, StringComparison.OrdinalIgnoreCase));

            if (null != exactMatch)
            {
                return [exactMatch];
            }

            // Otherwise, accept only unique prefixes.
            string[] matches = _commandsLower
                .Where(command => command.StartsWith(argument, StringComparison.OrdinalIgnoreCase))
                .ToArray();

            return matches;
        }

        private static string? GetCommand(string argument)
        {
            string[] matches = GetCommands(argument);

            return matches.Length == 1 ? matches[0] : null;
        }

        private static void Write(string text)
        {
            Console.Write(text);
        }

        private static void WriteLine(string text)
        {
            Console.WriteLine(text);
        }

    }
}
