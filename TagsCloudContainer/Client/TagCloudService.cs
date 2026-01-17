using TagsCloudContainer.Lemmatization;
using TagsCloudContainer.TagBuilder;
using TagsCloudContainer.TagsCloudVisualization.Render;
using TagsCloudContainer.TextReader;
using System.Drawing;

namespace TagsCloudContainer.Client;

public class TagCloudService(
    TextFileProcessor textFileProcessor,
    WordProcessor wordProcessor,
    ITagCloudBuilder builder,
    ICloudRenderer renderer) : ITagCloudService
{
    public Result<Bitmap> GenerateTagCloud(string inputFile, string outputPath, TagCloudSettings options)
    {
        return Result
            .Ok()
            .Then(_ => ReadWordsFromFile(textFileProcessor, inputFile))
            .Then(words => ProcessWords(wordProcessor, words, options))
            .Then(processedWords => CalculateFrequency(processedWords, options.TagsCount))
            .Then(frequency => CreateTags(builder, frequency, options))
            .Then(tags => CreateTagCloudImage(renderer, tags));
    }

    private static Result<string[]> ReadWordsFromFile(TextFileProcessor processor, string inputFile)
    {
        if (!File.Exists(inputFile))
            return Result.Fail<string[]>(
                $"Файл не найден: '{inputFile}'. Поместите файл в папку SourceFile/");

        return Result
            .Of(
                () => processor.GetWordsFromFile(inputFile),
                "Ошибка чтения файла"
            )
            .Then(wordsList => wordsList.Value.ToArray())
            .RefineError($"Не удалось прочитать '{inputFile}'");
    }

    private static Result<string[]> ProcessWords(
        WordProcessor processor,
        string[] words,
        TagCloudSettings options)
    {
        if (words.Length == 0)
            return Result.Fail<string[]>("Файл пустой");

        return Result
            .Of(() => processor
                .ExcludeWords(options.ExcludeWords)
                .AddWordFilter(w => w.Lemma.Length > options.MinWordLength)
                .Get(words)
            )
            .Then(lemmatizedWords => lemmatizedWords.Value.ToArray())  
            .RefineError("Ошибка лемматизации");
    }



    private static Result<Dictionary<string, int>> CalculateFrequency(
        string[] processedWords,
        int maxTagsCount)
    {
        if (processedWords.Length == 0)
            return Result.Fail<Dictionary<string, int>>("После фильтрации не осталось слов");

        var frequency = processedWords
            .GroupBy(w => w)
            .ToDictionary(g => g.Key, g => g.Count())
            .OrderByDescending(x => x.Value)
            .Take(maxTagsCount)
            .ToDictionary(x => x.Key, x => x.Value);

        return frequency.Count == 0
            ? Result.Fail<Dictionary<string, int>>("Не удалось выделить популярные слова")
            : Result.Ok(frequency);
    }

    private static Result<Tag[]> CreateTags(
        ITagCloudBuilder builder,
        Dictionary<string, int> frequency,
        TagCloudSettings options)
    {
        return Result
            .Of(
                () => builder.GetTagCloud(frequency, options.TagsCount, options.MinFontSize, options.MaxFontSize),
                "Ошибка создания тегов"
            )
            .Then(tagList => tagList.Value.ToArray())
            .RefineError("Шрифт не установлен");
    }


    private static Result<Bitmap> CreateTagCloudImage(
        ICloudRenderer renderer,
        Tag[] tags)
    {
        return tags.Length == 0
            ? Result.Fail<Bitmap>("Нет тегов для отображения")
            : Result.Of(() => renderer.CreateRectangleCloud(tags), "Ошибка рендеринга");
    }
}