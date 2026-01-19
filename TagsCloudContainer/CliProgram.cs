using System;
using System.Drawing;
using System.Linq;
using CommandLine;
using CommandLine.Text;
using TagsCloudContainer.Classes;

namespace TagsCloudContainer
{
    public class CliProgram
    {
        public static void Main(string[] args)
        {
            var result = RunProgram(args);
            
            if (result.IsSuccess)
            {
                Console.WriteLine("Tag cloud generated successfully!");
            }
            else
            {
                Console.WriteLine($"Error: {result.Error}");
                Environment.Exit(1);
            }
        }
        
        public static Result<None> RunProgram(string[] args)
        {
            var parser = new Parser(with => with.HelpWriter = null);
            var parseResult = parser.ParseArguments<CommandLineOptions>(args);

            return parseResult.MapResult(
                options => RunApplication(options),          
                errors => Result.Fail<None>("Invalid command line arguments")
            );
        }
        
        
        private static Result<None> RunApplication(CommandLineOptions cliOptions)
        {
            return ParseApplicationOptions(cliOptions)
                .Then(appOptions => 
                {
                    Console.WriteLine($"Input file: {appOptions.InputFile}");
                    Console.WriteLine($"Output file: {appOptions.OutputFile}");
                    Console.WriteLine($"Image size: {appOptions.Size.Width}x{appOptions.Size.Height}");
                    Console.WriteLine($"Colors: {appOptions.FontColor.Name} on {appOptions.BackgroundColor.Name}");
                    
                    return GetFilterConfig(cliOptions)
                        .Then(filterConfig => CreateColorSchemeFromCli(cliOptions)
                            .Then(colorScheme => CreateCompositionAndRun(appOptions, filterConfig, colorScheme)));
                });
        }
        
        private static Result<ApplicationOptions> ParseApplicationOptions(CommandLineOptions cliOptions)
        {
            return ParseSize(cliOptions.Size)
                .Then(size => ParseColor(cliOptions.FontColor)
                    .Then(fontColor => ParseColor(cliOptions.BackgroundColor)
                        .Then(backgroundColor =>
                        {
                            if (string.IsNullOrWhiteSpace(cliOptions.InputFile))
                            {
                                return Result.Fail<ApplicationOptions>("Input file is required");
                            }


                            if (string.IsNullOrWhiteSpace(cliOptions.OutputFile))
                            {
                                return Result.Fail<ApplicationOptions>("Output file is required");
                            }
                            
                            var outputExt = Path.GetExtension(cliOptions.OutputFile)?.ToLower();
                            var supportedExts = new[] { ".png", ".jpg", ".jpeg", ".bmp", ".gif" };
                            if (!string.IsNullOrEmpty(outputExt) && !supportedExts.Contains(outputExt))
                            {
                                return Result.Fail<ApplicationOptions>(
                                    $"Unsupported output format: {outputExt}");
                            }
                                
                            
                            var appOptions = new ApplicationOptions
                            {
                                InputFile = cliOptions.InputFile,
                                OutputFile = cliOptions.OutputFile,
                                Size = size,
                                Font = cliOptions.Font,
                                FontColor = fontColor,
                                BackgroundColor = backgroundColor,
                                Algorithm = cliOptions.Algorithm,
                                AlgorithmParameters = new Dictionary<string, object>
                                {
                                    ["SpiralCoefficient"] = cliOptions.SpiralCoefficient,
                                    ["StartAngle"] = cliOptions.StartAngle
                                }
                            };
                            
                            return Result.Ok(appOptions);
                        })));
        }
        
        
        private static Result<IColorScheme> CreateColorSchemeFromCli(CommandLineOptions cliOptions)
        {
            return ParseColor(cliOptions.FontColor)
                .Then(fontColor =>
                {
                    var schemeName = cliOptions.ColorScheme?.ToLower() ?? "single";
                    
                    return schemeName switch
                    {
                        "random" => Result.Ok<IColorScheme>(new RandomColorScheme()),
                        "single" => Result.Ok<IColorScheme>(new SingleColorScheme(fontColor)),
                        "gradient" => Result.Ok<IColorScheme>(new GradientColorScheme(fontColor)),
                        _ => Result.Fail<IColorScheme>(
                            $"Unknown color scheme: {cliOptions.ColorScheme}")
                    };
                });
        }
        
        private static Result<string> GetFilterConfig(CommandLineOptions options)
        {
            if (options.NoExclude)
            {
                return Result.Ok<string>(null);
            }
            
            if (!string.IsNullOrEmpty(options.ExcludeFile))
            {
                if (!File.Exists(options.ExcludeFile))
                {
                    Console.WriteLine($"Warning: Exclude file '{options.ExcludeFile}' not found.");
                    return Result.Ok<string>(null);
                }
                return Result.Ok(options.ExcludeFile);
            }
            
            return Result.Ok<string>(null);
        }

        
        private static Result<Size> ParseSize(string sizeStr)
        {
            if (string.IsNullOrWhiteSpace(sizeStr))
            {
                return Result.Fail<Size>("Size parameter is required");
            }
            
            var parts = sizeStr.Split('x', 'X');
            if (parts.Length != 2 || !int.TryParse(parts[0], out int width) ||
                !int.TryParse(parts[1], out int height))
            {
                return Result.Fail<Size>($"Invalid size format: '{sizeStr}' (should be WIDTHxHEIGHT)");
            }

            if (width <= 0 || height <= 0)
            {
                return Result.Fail<Size>($"Size must be positive: {width}x{height}");
            }
            
            return Result.Ok(new Size(width, height));
        }
        
        
        private static Result<Color> ParseColor(string colorName)
        {
            if (string.IsNullOrWhiteSpace(colorName))
            {
                return Result.Fail<Color>("Color name cannot be empty");
            }
            
            try
            {
                var color = Color.FromName(colorName);

                if (!color.IsKnownColor && color.A == 0 && color.R == 0 && color.G == 0 && color.B == 0)
                {
                    return Result.Fail<Color>($"Unknown color: {colorName}");
                }
                
                return Result.Ok(color);
            }
            catch (Exception ex)
            {
                return Result.Fail<Color>($"Invalid color '{colorName}': {ex.Message}");
            }
        }
        
        private static Result<None> CreateCompositionAndRun(
            ApplicationOptions appOptions, 
            string filterConfig, 
            IColorScheme colorScheme)
        {
            var composition = new Composition(appOptions, filterConfig, colorScheme);
            var app = composition.CloudApplication;
                
            var result = app.Run(appOptions);
                
            if (result.IsSuccess)
            {
                Console.WriteLine($"Cloud saved to: {appOptions.OutputFile}");
                return Result.Ok();
            }
            else 
            { 
                return result;
            }
   
        }
        
        public class ProgramService
        {
            private readonly IWordSource _wordSource;
            private readonly IWordsPreprocessor _preprocessor;
            private readonly ICloudBuilder<SpiralParameters> _cloudBuilder;
            private readonly IImageDrawer _drawer;
            private readonly IWordFilter _wordFilter;
        
            public ProgramService(
                IWordSource wordSource,
                IWordsPreprocessor preprocessor,
                ICloudBuilder<SpiralParameters> cloudBuilder,
                IImageDrawer drawer,
                IWordFilter wordFilter)
            {
                _wordSource = wordSource;
                _preprocessor = preprocessor;
                _cloudBuilder = cloudBuilder;
                _drawer = drawer;
                _wordFilter = wordFilter;
            }
            
        }
    }
}