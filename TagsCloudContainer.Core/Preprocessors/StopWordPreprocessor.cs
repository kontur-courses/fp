using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer.Core.Preprocessors;

public class StopWordPreprocessor : IWordsPreprocessor
{
    private readonly HashSet<string> stopWords = new()
    {
        "а", "без", "бы", "было", "в", "ваш", "вдруг", "весь", "во", "вот", "все", "вся", "вы", "да", "даже", "для",
        "до", "его", "ее", "ему", "если", "еще", "же", "за", "и", "из", "или", "их", "к", "как", "когда", "либо",
        "между", "меня", "мне", "мой", "мы", "на", "над", "наш", "не", "нет", "но", "ну", "о", "об", "он", "она",
        "они", "оно", "от", "по", "под", "потому", "поэтому", "при", "про", "с", "со", "теперь", "так", "такой",
        "твой", "то", "тот", "только", "ты", "у", "через", "что", "чтобы", "этот", "я",
    };

    public IEnumerable<string> Prepare(IEnumerable<string> words)
    {
        foreach (var word in words)
        {
            if (!stopWords.Contains(word))
                yield return word;
        }
    }
}