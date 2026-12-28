using Autofac;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Moq;
using System.Drawing;
using TagsCloudContainer.Core;
using TagsCloudContainer.Core.Abstractions;
using TagsCloudContainer.Core.Factories;
using TagsCloudContainer.Core.Painters;
using TagsCloudContainer.Core.Preprocessors;
using TagsCloudContainer.Core.Saver;
using TagsCloudContainer.Core.WordSources;
using TagsCloudResult;
using TagsCloudVisualization;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;

namespace TagsCloudContainer.Tests;

[TestFixture]
public class TagCloudGeneratorTests
{
    [Test]
    public void Generate_ShouldReturnBitmapOfCorrectSize()
    {
        var mockTextSource = new Mock<ITextSource>();
        mockTextSource.Setup(x => x.GetLines(It.IsAny<string>()))
            .Returns(Result.Ok<IEnumerable<string>>(new[] { "apple banana apple cherry" }));

        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        mockPainter.Setup(x => x.GetColor(It.IsAny<int>(), It.IsAny<int>()))
            .Returns(Color.Black);

        var layouter = new CircularCloudLayouter(new Point(400, 300));
        var preprocessors = new List<IWordsPreprocessor>
        {
            new LowerCasePreprocessor(),
            new StopWordPreprocessor()
        };

        var generator = new TagCloudGenerator(mockTextSource.Object, splitter, preprocessors, mockPainter.Object, layouter);

        var result = generator.Generate("dummy.txt", 800, 600, new Font("Arial", 12));
        

        Assert.That(result.IsSuccess, Is.True);
        using var bitmap = result.GetValueOrThrow();
        Assert.That(bitmap.Width, Is.EqualTo(800));
        Assert.That(bitmap.Height, Is.EqualTo(600));
    }

    [Test]
    public void Generate_ShouldNormalizeWordsToLowerCase()
    {
        var mockTextSource = new Mock<ITextSource>();
        mockTextSource.Setup(x => x.GetLines(It.IsAny<string>()))
            .Returns(Result.Ok<IEnumerable<string>>(new[] { "Apple apple APPLE" }));

        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var preprocessors = new List<IWordsPreprocessor> { new LowerCasePreprocessor() };

        var generator = new TagCloudGenerator(mockTextSource.Object, splitter, preprocessors, mockPainter.Object, layouter);

        var result = generator.Generate("dummy.txt", 800, 600, new Font("Arial", 12));

        Assert.That(result.IsSuccess, Is.True, result.Error);
        using var bitmap = result.GetValueOrThrow();

        mockPainter.Verify(x => x.GetColor(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
    }

    [Test]
    public void Generate_ShouldThrowException_WhenNoValidWordsFound()
    {
        var mockTextSource = new Mock<ITextSource>();
        mockTextSource.Setup(x => x.GetLines(It.IsAny<string>()))
            .Returns(Result.Ok<IEnumerable<string>>(new[] { "и в на" }));

        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var preprocessors = new List<IWordsPreprocessor>
        {
            new LowerCasePreprocessor(),
            new StopWordPreprocessor()
        };

        var generator = new TagCloudGenerator(mockTextSource.Object, splitter, preprocessors, mockPainter.Object, layouter);

        var result = generator.Generate("dummy.txt", 800, 600, new Font("Arial", 12));

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не найдено"));
    }

    [TestCase("и")]
    [TestCase("в")]
    [TestCase("на")]
    [TestCase("но")]
    [TestCase("он")]
    [TestCase("я")]
    public void StopWordPreprocessor_ShouldRemoveStopWords(string word)
    {
        var preprocessor = new StopWordPreprocessor();
        var result = preprocessor.Prepare(new[] { word }).ToList();

        Assert.That(result, Is.Empty, $"Word '{word}' should be filtered out");
    }

    [TestCase("программирование")]
    [TestCase("код")]
    [TestCase("данные")]
    public void StopWordPreprocessor_ShouldKeepNormalWords(string word)
    {
        var preprocessor = new StopWordPreprocessor();
        var result = preprocessor.Prepare(new[] { word }).ToList();

        Assert.That(result, Does.Contain(word), $"Word '{word}' should not be filtered out.");
    }

    [Test]
    public void SolidColorPainter_ShouldAlwaysReturnSameColor()
    {
        var color = Color.Red;
        var painter = new SolidColorPainter(color);

        var color1 = painter.GetColor(1, 10);
        var color2 = painter.GetColor(10, 10);

        Assert.That(color1, Is.EqualTo(color));
        Assert.That(color2, Is.EqualTo(color));
    }

    [Test]
    public void GradientColorPainter_ShouldReturnDifferentColors_ForDifferentFrequencies()
    {
        var painter = new GradientColorPainter();
        var rareColor = painter.GetColor(1, 10);
        var frequentColor = painter.GetColor(10, 10);
        Assert.That(rareColor, Is.Not.EqualTo(frequentColor));
    }

    [Test]
    public void FileTextSource_ShouldReadTxtFile()
    {
        var tempFile = Path.GetTempFileName() + ".txt";
        File.WriteAllText(tempFile, "apple banana");

        var txtSource = new TxtTextSource();
        var source = new FileTextSource(new DocTextSource(), txtSource);

        var result = source.GetLines(tempFile);
        Assert.That(result.IsSuccess, Is.True, result.Error);

        var lines = result.GetValueOrThrow().ToList();

        Assert.That(lines, Has.Count.EqualTo(1));
        Assert.That(lines[0], Is.EqualTo("apple banana"));

        File.Delete(tempFile);
    }

    [Test]
    public void FileTextSource_ShouldReadDocxFile()
    {
        var tempFile = Path.GetTempFileName() + ".docx";

        using (var wordDocument = WordprocessingDocument.Create(tempFile, WordprocessingDocumentType.Document))
        {
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = new Document(new Body(new Paragraph(new Run(new Text("hello world")))));
        }

        var source = new FileTextSource(new DocTextSource(), new TxtTextSource());

        var result = source.GetLines(tempFile);
        Assert.That(result.IsSuccess, Is.True, result.Error);

        var lines = result.GetValueOrThrow().ToList();

        Assert.That(lines, Has.Count.EqualTo(1));
        Assert.That(lines[0], Is.EqualTo("hello world"));

        File.Delete(tempFile);
    }

    [Test]
    public void PngImageSaver_ShouldSaveBitmapToFile()
    {
        var saver = new PngImageSaver();
        var tempFile = Path.GetTempFileName() + ".png";
        using var bitmap = new Bitmap(100, 100);

        saver.Save(bitmap, tempFile);

        Assert.That(File.Exists(tempFile), Is.True, "File should be created.");

        var fileInfo = new FileInfo(tempFile);
        Assert.That(fileInfo.Length, Is.GreaterThan(0), "File should not be empty.");

        File.Delete(tempFile);
    }

    [Test]
    public void Container_ShouldResolveGeneratorWithAllDependencies()
    {
        var settings = new GeneratorSettings
        {
            TextSource = "dummy.txt",
            Painter = new RandomColorPainter(),
            TagCloudCenter = new Point(400, 300)
        };

        var builder = new ContainerBuilder();
        builder.RegisterCoreDependencies(settings);
        var container = builder.Build();
        using var scope = container.BeginLifetimeScope();

        Assert.DoesNotThrow(() =>
        {
            var generator = scope.Resolve<TagCloudGenerator>();
            Assert.That(generator, Is.Not.Null);
            Assert.That(scope.Resolve<IImageSaver>(), Is.Not.Null);
        });
    }

    [Test]
    public void Container_ShouldResolveGenerator_WithSolidPainter()
    {
        var settings = new GeneratorSettings
        {
            TextSource = "dummy.txt",
            Painter = new SolidColorPainter(Color.Red),
            TagCloudCenter = new Point(400, 300)
        };

        var builder = new ContainerBuilder();
        builder.RegisterCoreDependencies(settings);
        var container = builder.Build();
        using var scope = container.BeginLifetimeScope();

        var painterFactory = scope.Resolve<IPainterFactory>();
        var painter = scope.Resolve<IPainter>();

        Assert.DoesNotThrow(() =>
        {
            var generator = scope.Resolve<TagCloudGenerator>();
            Assert.That(generator, Is.Not.Null);
        });

        Assert.That(painter.GetColor(1, 1), Is.EqualTo(Color.Red));
    }

    [Test]
    public void FontHelper_CreateFont_ValidFamily_ReturnsOk()
    {
        var result = FontHelper.CreateFont("Arial", 12f);

        Assert.That(result.IsSuccess, Is.True, result.Error);
        using var font = result.GetValueOrThrow();
        Assert.That(font.Name, Is.EqualTo("Arial"));
    }

    [Test]
    public void FontHelper_CreateFont_EmptyFamily_ReturnsFailure()
    {
        var result = FontHelper.CreateFont("", 12f);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не указано"));
    }

    [TestCase(0f)]
    [TestCase(-1f)]
    [TestCase(-100f)]
    public void FontHelper_CreateFont_NonPositiveSize_ReturnsFailure(float size)
    {
        var result = FontHelper.CreateFont("Arial", size);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("положительным"));
    }

    [Test]
    public void FontHelper_CreateFont_UnknownFamily_ReturnsFailure()
    {
        var result = FontHelper.CreateFont("ThisFontDoesNotExist12345", 12f);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не найден"));
        Assert.That(result.Error, Does.Contain("ThisFontDoesNotExist12345"));
    }

    [TestCase(0, 600)]
    [TestCase(-1, 600)]
    [TestCase(800, 0)]
    [TestCase(800, -1)]
    public void Generate_NonPositiveDimensions_ReturnsFailure(int width, int height)
    {
        var mockTextSource = new Mock<ITextSource>();
        mockTextSource.Setup(x => x.GetLines(It.IsAny<string>()))
            .Returns(Result.Ok<IEnumerable<string>>(new[] { "apple banana" }));

        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var preprocessors = new List<IWordsPreprocessor> { new LowerCasePreprocessor() };

        var generator = new TagCloudGenerator(mockTextSource.Object, splitter, preprocessors, mockPainter.Object, layouter);

        var result = generator.Generate("dummy.txt", width, height, new Font("Arial", 12));

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("положительным"));
    }

    [Test]
    public void Generate_CloudDoesNotFit_ReturnsFailure()
    {
        var mockTextSource = new Mock<ITextSource>();
        mockTextSource.Setup(x => x.GetLines(It.IsAny<string>()))
            .Returns(Result.Ok<IEnumerable<string>>(
                new[] { "apple banana cherry date elderberry fig grape honeydew kiwi lemon mango" }));

        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        mockPainter.Setup(x => x.GetColor(It.IsAny<int>(), It.IsAny<int>()))
            .Returns(Color.Black);

        var layouter = new CircularCloudLayouter(new Point(10, 10));
        var preprocessors = new List<IWordsPreprocessor> { new LowerCasePreprocessor() };

        var generator = new TagCloudGenerator(mockTextSource.Object, splitter, preprocessors, mockPainter.Object, layouter);

        var result = generator.Generate("dummy.txt", 50, 50, new Font("Arial", 12));

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не влезло").Or.Contain("Не удалось найти место").Or.Contain("радиуса"));
    }

    [Test]
    public void Generate_NullFont_ReturnsFailure()
    {
        var mockTextSource = new Mock<ITextSource>();
        var splitter = new RegexWordsSplitter();
        var mockPainter = new Mock<IPainter>();
        var layouter = new CircularCloudLayouter(new Point(500, 500));
        var preprocessors = new List<IWordsPreprocessor>();

        var generator = new TagCloudGenerator(mockTextSource.Object, splitter, preprocessors, mockPainter.Object, layouter);

        var result = generator.Generate("dummy.txt", 800, 600, null!);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("Шрифт"));
    }

    [Test]
    public void TxtTextSource_GetLines_EmptyPath_ReturnsFailure()
    {
        var source = new TxtTextSource();

        var result = source.GetLines("");

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не указан"));
    }

    [Test]
    public void TxtTextSource_GetLines_FileNotFound_ReturnsFailure()
    {
        var source = new TxtTextSource();

        var result = source.GetLines(Path.Combine(Path.GetTempPath(), "nonexistent_12345.txt"));

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не найден"));
    }

    [Test]
    public void TxtTextSource_GetLines_InvalidCharactersInPath_ReturnsFailure()
    {
        var source = new TxtTextSource();

        var invalidPath = "C:\\<>|?*\\file.txt";

        var result = source.GetLines(invalidPath);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не найден").Or.Contain("Некорректный"));
    }

    [Test]
    public void TxtTextSource_GetLines_PathTooLong_ReturnsFailure()
    {
        var source = new TxtTextSource();

        var tooLongPath = Path.Combine(Path.GetTempPath(), new string('a', 300) + ".txt");

        var result = source.GetLines(tooLongPath);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("длинный").Or.Contain("не найден").Or.Contain("Некорректный"));
    }

    [Test]
    public void TxtTextSource_GetLines_ValidFile_ReturnsOk()
    {
        var tempFile = Path.GetTempFileName() + ".txt";
        File.WriteAllText(tempFile, "apple banana");
        var source = new TxtTextSource();

        try
        {
            var result = source.GetLines(tempFile);

            Assert.That(result.IsSuccess, Is.True, result.Error);
            var lines = result.GetValueOrThrow().ToList();
            Assert.That(lines, Has.Count.EqualTo(1));
            Assert.That(lines[0], Is.EqualTo("apple banana"));
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }

    [Test]
    public void FileTextSource_GetLines_EmptyPath_ReturnsFailure()
    {
        var source = new FileTextSource(new DocTextSource(), new TxtTextSource());

        var result = source.GetLines("");

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не указан"));
    }

    [Test]
    public void FileTextSource_GetLines_UnsupportedExtension_ReturnsFailure()
    {
        var source = new FileTextSource(new DocTextSource(), new TxtTextSource());

        var result = source.GetLines("file.pdf");

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не поддерживается"));
        Assert.That(result.Error, Does.Contain("pdf"));
    }

    [Test]
    public void DocTextSource_GetLines_FileNotFound_ReturnsFailure()
    {
        var source = new DocTextSource();

        var result = source.GetLines(Path.Combine(Path.GetTempPath(), "nonexistent_12345.docx"));

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не найден"));
    }

    [Test]
    public void DocTextSource_GetLines_EmptyPath_ReturnsFailure()
    {
        var source = new DocTextSource();

        var result = source.GetLines("");

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не указан"));
    }

    [Test]
    public void DocTextSource_GetLines_CorruptedDocx_ReturnsFailure()
    {
        var tempFile = Path.GetTempFileName() + ".docx";
        File.WriteAllText(tempFile, "not a valid docx content");

        try
        {
            var source = new DocTextSource();
            var result = source.GetLines(tempFile);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Error,Does.Contain("повреждён").Or.Contain("формат"));
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }

    [Test]
    public void DocTextSource_GetLines_TxtRenamedToDocx_ReturnsFailure()
    {
        var tempFile = Path.GetTempFileName() + ".docx";
        File.WriteAllText(tempFile, "Это обычный текст, а не документ Word");

        try
        {
            var source = new DocTextSource();
            var result = source.GetLines(tempFile);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Error,
                Does.Contain("повреждён").Or.Contain("формат"));
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }

    [Test]
    public void DocTextSource_GetLines_ValidDocx_ReturnsOk()
    {
        var tempFile = Path.GetTempFileName() + ".docx";

        try
        {
            using (var wordDocument = WordprocessingDocument.Create(tempFile, WordprocessingDocumentType.Document))
            {
                var mainPart = wordDocument.AddMainDocumentPart();
                mainPart.Document = new Document(new Body(new Paragraph(new Run(new Text("hello world")))));
            }

            var source = new DocTextSource();
            var result = source.GetLines(tempFile);

            Assert.That(result.IsSuccess, Is.True, result.Error);
            var lines = result.GetValueOrThrow().ToList();
            Assert.That(lines, Has.Count.EqualTo(1));
            Assert.That(lines[0], Is.EqualTo("hello world"));
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }

    [Test]
    public void PainterFactory_GetPainter_NamedColor_ReturnsSolidPainter()
    {
        var factory = new PainterFactory(new IPainter[]
        {
            new RandomColorPainter(),
            new GradientColorPainter()
        });

        var result = factory.GetPainter("random", "Red");

        Assert.That(result.IsSuccess, Is.True, result.Error);
        var painter = result.GetValueOrThrow();
        Assert.That(painter.Name, Is.EqualTo("Solid"));
        Assert.That(painter.GetColor(1, 10), Is.EqualTo(Color.Red));
    }

    [Test]
    public void PainterFactory_GetPainter_HexColor_ReturnsSolidPainter()
    {
        var factory = new PainterFactory(new IPainter[]
        {
            new RandomColorPainter(),
            new GradientColorPainter()
        });

        var result = factory.GetPainter("random", "#FF0000");

        Assert.That(result.IsSuccess, Is.True, result.Error);
        var painter = result.GetValueOrThrow();
        Assert.That(painter.Name, Is.EqualTo("Solid"));
        Assert.That(painter.GetColor(1, 10), Is.EqualTo(Color.FromArgb(255, 0, 0)));
    }

    [Test]
    public void PainterFactory_GetPainter_ShortHexColor_ReturnsSolidPainter()
    {
        var factory = new PainterFactory(new IPainter[]
        {
            new RandomColorPainter(),
            new GradientColorPainter()
        });

        var result = factory.GetPainter("random", "#F00");

        Assert.That(result.IsSuccess, Is.True, result.Error);
        var painter = result.GetValueOrThrow();
        Assert.That(painter.GetColor(1, 10), Is.EqualTo(Color.FromArgb(255, 0, 0)));
    }

    [Test]
    public void PainterFactory_GetPainter_HexColorWithSpaces_ReturnsSolidPainter()
    {
        var factory = new PainterFactory(new IPainter[]
        {
            new RandomColorPainter(),
            new GradientColorPainter()
        });

        var result = factory.GetPainter("random", "  #00FF00  ");

        Assert.That(result.IsSuccess, Is.True, result.Error);
        var painter = result.GetValueOrThrow();
        Assert.That(painter.GetColor(1, 10), Is.EqualTo(Color.FromArgb(0, 255, 0)));
    }

    [Test]
    public void PainterFactory_GetPainter_UnknownColorName_ReturnsFailure()
    {
        var factory = new PainterFactory(new IPainter[]
        {
            new RandomColorPainter(),
            new GradientColorPainter()
        });

        var result = factory.GetPainter("random", "NotAColor");

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не распознан"));
        Assert.That(result.Error, Does.Contain("HEX"));
    }

    [Test]
    public void PainterFactory_GetPainter_InvalidHex_ReturnsFailure()
    {
        var factory = new PainterFactory(new IPainter[]
        {
            new RandomColorPainter(),
            new GradientColorPainter()
        });

        var result = factory.GetPainter("random", "#GGGGGG");

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не распознан"));
    }

    [Test]
    public void PainterFactory_GetPainter_EmptyColor_ReturnsFailure()
    {
        var factory = new PainterFactory(new IPainter[]
        {
            new RandomColorPainter(),
            new GradientColorPainter()
        });

        var result = factory.GetPainter("random", "");

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не указан"));
    }

    [Test]
    public void PainterFactory_GetPainter_UnknownPainterType_ReturnsFailure()
    {
        var factory = new PainterFactory(new IPainter[]
        {
            new RandomColorPainter(),
            new GradientColorPainter()
        });

        var result = factory.GetPainter("unknown");

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("Неизвестный тип"));
        Assert.That(result.Error, Does.Contain("Random"));
        Assert.That(result.Error, Does.Contain("Gradient"));
    }

    [Test]
    public void PainterFactory_GetPainter_RandomPainter_ReturnsRandomPainter()
    {
        var factory = new PainterFactory(new IPainter[]
        {
            new RandomColorPainter(),
            new GradientColorPainter()
        });

        var result = factory.GetPainter("random");

        Assert.That(result.IsSuccess, Is.True, result.Error);
        Assert.That(result.GetValueOrThrow().Name, Is.EqualTo("Random"));
    }

    [Test]
    public void PainterFactory_GetPainter_GradientPainter_ReturnsGradientPainter()
    {
        var factory = new PainterFactory(new IPainter[]
        {
            new RandomColorPainter(),
            new GradientColorPainter()
        });

        var result = factory.GetPainter("gradient");

        Assert.That(result.IsSuccess, Is.True, result.Error);
        Assert.That(result.GetValueOrThrow().Name, Is.EqualTo("Gradient"));
    }

    [Test]
    public void Options_GetFullOutputPath_UnwritableDirectory_ReturnsFailure()
    {
        var options = new Options
        {
            OutputPath = "C:\\<>|?*\\cloud.png"
        };

        var result = options.GetFullOutputPath();

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("недопустимые символы")
            .Or.Contain("Некорректный")
            .Or.Contain("Не удалось создать"));
    }

    [Test]
    public void Options_GetFullOutputPath_EmptyPath_ReturnsFailure()
    {
        var options = new Options { OutputPath = "" };

        var result = options.GetFullOutputPath();

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не указан"));
    }

    [Test]
    public void PngImageSaver_Save_UnwritablePath_ReturnsFailure()
    {
        var saver = new PngImageSaver();
        using var bitmap = new Bitmap(100, 100);

        var invalidPath = "C:\\<>|?*\\cloud.png";

        var result = saver.Save(bitmap, invalidPath);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("Нет доступа")
            .Or.Contain("Не удалось сохранить")
            .Or.Contain("недопустимые символы"));
    }

    [Test]
    public void PngImageSaver_Save_EmptyPath_ReturnsFailure()
    {
        var saver = new PngImageSaver();
        using var bitmap = new Bitmap(100, 100);

        var result = saver.Save(bitmap, "");

        Assert.That(result.IsSuccess, Is.False);
    }

    [Test]
    public void DocTextSource_GetLines_CorruptedDocx_MessageMentionsCorruption()
    {
        var tempFile = Path.GetTempFileName() + ".docx";
        File.WriteAllText(tempFile, "not a valid docx content");

        try
        {
            var source = new DocTextSource();
            var result = source.GetLines(tempFile);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.Error, Does.Contain("повреждён").Or.Contain("неверный формат"));
            Assert.That(result.Error, Does.Contain("Word").Or.Contain("docx"));
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }

    [Test]
    public void Options_GetFullInputPath_EmptyPath_ReturnsFailure()
    {
        var options = new Options { InputPath = "" };

        var result = options.GetFullInputPath();

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не указан"));
    }

    [Test]
    public void Options_GetFullInputPath_InvalidCharacters_ReturnsFailure()
    {
        var options = new Options { InputPath = "C:\\<>|?*\\file.txt" };

        var result = options.GetFullInputPath();

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("недопустимые символы").Or.Contain("Некорректный"));
    }

    [Test]
    public void Options_GetFullInputPath_FileNotFound_ReturnsFailure()
    {
        var options = new Options
        {
            InputPath = Path.Combine(Path.GetTempPath(), "nonexistent_12345.txt")
        };

        var result = options.GetFullInputPath();

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Does.Contain("не найден"));
    }

    [Test]
    public void Options_GetFullOutputPath_ValidPath_CreatesDirectory()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"tagscloud_test_{Guid.NewGuid()}");
        var outputPath = Path.Combine(tempDir, "cloud.png");

        try
        {
            var options = new Options { OutputPath = outputPath };
            var result = options.GetFullOutputPath();

            Assert.That(result.IsSuccess, Is.True, result.Error);
            Assert.That(Directory.Exists(tempDir), Is.True);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }
    }
}