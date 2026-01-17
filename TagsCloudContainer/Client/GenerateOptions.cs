using CommandLine;
using System.Drawing;

namespace TagsCloudContainer.Client;

[Verb("generate", HelpText = "Generate tag cloud from text file")]
public class GenerateOptions
{
    [Option('i', "input", Required = false,
        Default = "ГарриПоттерНаРусском.txt",
        HelpText = "Input text file path (default: SourceFile/ГарриПоттерНаРусском.txt)")]
    public string InputFilePath { get; set; } = "ГарриПоттерНаРусском.txt";

    [Option('o', "output", Required = false, Default = "tagCloud.png",
        HelpText = "Output image path (default: tagCloud.png)")]
    public string OutputFilePath { get; set; } = "tagCloud.png";

    [Option('t', "tags", Default = 150, HelpText = "Tags count (default: 150)")]
    public int TagCount { get; set; } = 150;

    [Option('m', "min-font", Default = 10, HelpText = "Min font size (default: 10)")]
    public int MinFontSize { get; set; } = 10;

    [Option('M', "max-font", Default = 90, HelpText = "Max font size (default: 90)")]
    public int MaxFontSize { get; set; } = 90;

    [Option('e', "exclude", Separator = ',', HelpText = "Words to exclude (comma-separated)")]
    public IEnumerable<string> ExcludeWords { get; set; } = [];

    [Option('l', "min-length", Default = 2, HelpText = "Min word length (default: 2)")]
    public int MinWordLength { get; set; } = 2;

    [Option('f', "font", Default = "Arial", HelpText = "Font name (default: Arial)")]
    public string FontName { get; set; } = "Arial";

    [Option('s', "font-style", Default = "Regular",
        HelpText = "Font style: Regular,Bold,Italic,BoldItalic (default: Regular)")]
    public string FontStyle { get; set; } = "Bold";
}