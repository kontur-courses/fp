using System.Drawing;

namespace TagCloudContainer;

public class TagCloudSettings
{
    public string InputFilePath { get; set; } = "input.txt";

    public string OutputFilePath { get; set; } = "tagcloud.png";
    public int ImageWidth { get; set; } = 1000;
    public int ImageHeight { get; set; } = 1000;
    public Color BackgroundColor { get; set; } = Color.White;

    public string FontFamily { get; set; } = "Arial";
}