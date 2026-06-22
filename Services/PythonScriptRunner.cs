using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace FYPProject.Services
{
    public class PythonScriptRunner
    {
        private readonly string _scriptsDir;
        private readonly ILogger _logger;
        private readonly string? _hfToken;

        public PythonScriptRunner(ILogger<PythonScriptRunner> logger, IConfiguration configuration)
        {
            _logger = logger;
            _scriptsDir = Path.Combine(Directory.GetCurrentDirectory(), "PythonScripts");
            _hfToken = configuration["HuggingFace:ApiToken"];

            if (string.IsNullOrEmpty(_hfToken))
                _logger.LogWarning("HuggingFace:ApiToken not found in configuration.");
        }

        /// <summary>
        /// Detects Python executable path. Tries venv first, then system python.
        /// </summary>
        private string FindPythonPath()
        {
            var candidates = new[]
            {
                // 1. PROJECT VIRTUAL ENV (Highest Priority - contains all our packages)
                Path.Combine(Directory.GetCurrentDirectory(), "venv", "Scripts", "python.exe"),
                Path.Combine(Directory.GetCurrentDirectory(), ".venv", "Scripts", "python.exe"),
                Path.Combine(Directory.GetCurrentDirectory(), "venv", "bin", "python3"),
                Path.Combine(Directory.GetCurrentDirectory(), ".venv", "bin", "python3"),

                // 2. KNOWN INSTALLED PATHS
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AppData", "Local", "Programs", "Python", "Python311", "python.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AppData", "Local", "Programs", "Python", "Python312", "python.exe"),
                
                // 3. SYSTEM WIDE
                @"C:\Python311\python.exe",
                @"C:\Python312\python.exe",
                @"C:\Python310\python.exe",
            };

            foreach (var candidate in candidates)
            {
                if (File.Exists(candidate))
                {
                    _logger.LogInformation($"Found prioritized Python at: {candidate}");
                    return candidate;
                }
            }

            // Fall back to PATH-based python/python3
            _logger.LogWarning("Using 'python' from PATH (Venv not found).");
            return "python";
        }

        public async Task<string> RunScriptAsync(string scriptName, string args, int timeoutMs = 600_000)
        {
            var scriptPath = Path.Combine(_scriptsDir, scriptName);
            if (!File.Exists(scriptPath))
                throw new FileNotFoundException($"Python script not found: {scriptPath}");

            var pythonPath = FindPythonPath();

            var startInfo = new ProcessStartInfo
            {
                FileName = pythonPath,
                Arguments = $"\"{scriptPath}\" {args}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = _scriptsDir
            };

            // Always pass the HF token
            if (!string.IsNullOrEmpty(_hfToken))
                startInfo.Environment["HF_TOKEN"] = _hfToken;

            // Set up PATH for venv
            string pythonDir = Path.GetDirectoryName(pythonPath) ?? "";
            string currentPath = Environment.GetEnvironmentVariable("PATH") ?? "";

            // Prepend venv Scripts/bin directory to PATH so packages work
            if (!string.IsNullOrEmpty(pythonDir) && !currentPath.Contains(pythonDir))
            {
                startInfo.Environment["PATH"] = $"{pythonDir}{Path.PathSeparator}{currentPath}";
            }
            else
            {
                startInfo.Environment["PATH"] = currentPath;
            }

            // Disable Python warnings for cleaner output
            startInfo.Environment["PYTHONWARNINGS"] = "ignore";
            startInfo.Environment["PYTHONDONTWRITEBYTECODE"] = "1";

            using var process = new Process { StartInfo = startInfo };
            var output = new StringBuilder();
            var error = new StringBuilder();

            process.OutputDataReceived += (s, e) => { if (e.Data != null) output.AppendLine(e.Data); };
            process.ErrorDataReceived += (s, e) => { if (e.Data != null) { error.AppendLine(e.Data); _logger.LogDebug($"[PY:{scriptName}] {e.Data}"); } };

            _logger.LogInformation($"[PythonRunner] Running: {scriptName} {args}");

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            // Use the provided timeout
            var finished = await Task.Run(() => process.WaitForExit(timeoutMs));

            if (!finished)
            {
                try { process.Kill(); } catch { }
                throw new TimeoutException($"Python script '{scriptName}' timed out after {timeoutMs / 1000} seconds.");
            }

            var outputStr = output.ToString().Trim();
            var errorStr = error.ToString().Trim();

            if (process.ExitCode != 0)
            {
                _logger.LogError($"[PythonRunner] {scriptName} exited {process.ExitCode}. stderr: {errorStr}");
                throw new Exception($"Python script failed (exit {process.ExitCode}): {errorStr}");
            }

            _logger.LogInformation($"[PythonRunner] {scriptName} completed. Output: {outputStr.Substring(0, Math.Min(200, outputStr.Length))}");
            return outputStr;
        }
    }
}
