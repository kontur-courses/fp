using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using System.Text.Json;


namespace TagsCloudContainer.Lemmatization;

public class MyStemAnalyzer : IStemAnalyzer
{
    private readonly string _systemPath = Path.Combine(AppContext.BaseDirectory, "mystem.exe");

    private readonly ConcurrentDictionary<string, List<MyStemWord>> _cache = new();


    public Result<List<MyStemWord>> AnalyzeBatch(IEnumerable<string> words)
    {
        var inputWords = words.ToList();
        var uniqueWords = new HashSet<string>(inputWords, StringComparer.OrdinalIgnoreCase);
        var toProcess = new List<string>();
        var cachedAnalysis = new List<MyStemWord>();

        foreach (var word in uniqueWords)
        {
            if (_cache.TryGetValue(word, out var cached) && cached.Count > 0)
                cachedAnalysis.AddRange(cached);
            else
                toProcess.Add(word);
        }
    
        var newAnalysis = toProcess.Count > 0 
            ? ProcessBatch(toProcess)
            : Result.Ok(new List<MyStemWord>());

        return newAnalysis.Match(
            success => BuildFinalResult(inputWords, cachedAnalysis, success),
            error => Result.Fail<List<MyStemWord>>(error)
        );
    }
    
    private Result<List<MyStemWord>> BuildFinalResult(
        List<string> inputWords, 
        List<MyStemWord> cachedAnalysis, 
        List<MyStemWord> newAnalysis)
    {
        var allUniqueAnalysis = cachedAnalysis.Concat(newAnalysis).ToList();
        var wordToAnalysis = allUniqueAnalysis
            .GroupBy(w => w.Text.ToLowerInvariant())
            .ToDictionary(g => g.Key, g => g.First());

        var result = new List<MyStemWord>();
        foreach (var inputWord in inputWords)
        {
            var key = inputWord.ToLowerInvariant();
            if (wordToAnalysis.TryGetValue(key, out var analysisResult))
                result.Add(analysisResult);
        }
        
        foreach (var word in newAnalysis.Select(w => w.Text))
            _cache[word] = newAnalysis.Where(w => w.Text.Equals(word, StringComparison.OrdinalIgnoreCase)).ToList();

        return Result.Ok(result);
    }

    private Result<List<MyStemWord>> ProcessBatch(IEnumerable<string> words)
    {
        var inputText = string.Join("\n", words);

        return Result.Of(() =>
        {
            using var process = StartMyStemProcess();
            WriteInput(process, inputText);
            var output = ReadOutput(process);

            return process.ExitCode != 0
                ? throw new InvalidOperationException($"MyStem failed with exit code {process.ExitCode}")
                : ParseOutput(output);
        }, "MYSTEM_PROCESS_FAILED");
    }

    private Process StartMyStemProcess()
    {
        var psi = new ProcessStartInfo
        {
            FileName = _systemPath,
            Arguments = "-n -i --format json",
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            StandardInputEncoding = Encoding.UTF8,
            CreateNoWindow = true
        };

        var process = new Process { StartInfo = psi };
        process.Start();
        return process;
    }

    private static void WriteInput(Process process, string input)
    {
        using var writer = process.StandardInput;
        writer.WriteLine(input);
        writer.Close();
    }

    private static string ReadOutput(Process process)
    {
        var output = process.StandardOutput.ReadToEnd();
        process.StandardError.ReadToEnd();
        process.WaitForExit();
        return output;
    }

    private static List<MyStemWord> ParseOutput(string output)
    {
        var result = new List<MyStemWord>();

        var lines = output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            var item = JsonSerializer.Deserialize<JsonElement>(line.Trim());

            if (!item.TryGetProperty("analysis", out var analysis) || analysis.GetArrayLength() == 0)
                continue;

            var chosenAnalysis = analysis[0];

            if (!chosenAnalysis.TryGetProperty("lex", out var lex))
                continue;

            var gr = chosenAnalysis.TryGetProperty("gr", out var grProp) ? grProp.GetString() ?? "" : "";

            result.Add(new MyStemWord
            {
                Text = item.TryGetProperty("text", out var textProp) ? textProp.GetString() ?? "" : "",
                Lemma = lex.GetString() ?? "",
                Pos = ParsePosTag(gr)
            });
        }

        return result;
    }


    private static string ParsePosTag(string gr)
    {
        var parts = gr.Split(',', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length > 0 ? parts[0].Trim().Split('=')[0].Trim() : string.Empty;
    }
}