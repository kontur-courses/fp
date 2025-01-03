using TagCloud.Utility;
using WeCantSpell.Hunspell;

namespace TagCloud.WordsFilter;

public class BoringWordsFilter : IWordsFilter
{
    private const string EngDic = "Dictionaries/EnUS.dic";
    private const string EngAff = "Dictionaries/EnUS.aff";

    public Result<List<string>> ApplyFilter(List<string> words) => 
        File.Exists(EngDic) && File.Exists(EngAff) 
            ? WordList.CreateFromFiles(EngDic, EngAff).AsResult()
                .Then(wl => words.Where(w => !IsBoring(w, wl)).ToList()) 
            : Result.Fail<List<string>>("Cannot find dictionaries."); 
    
    private static WordEntryDetail[] CheckDetails(string word, WordList wordList)
    {
        var details = wordList.CheckDetails(word);
        return wordList[string.IsNullOrEmpty(details.Root) ? word : details.Root];
    } 

    private static bool IsBoring(string word, WordList wordList)
    {
        var details = CheckDetails(word, wordList);
        return IsInWordList(details) && IsBoringMorph(details);
    }

    private static bool IsInWordList(WordEntryDetail[] details) => 
        details.Length != 0 && details[0].Morphs.Count != 0;

    private static bool IsBoringMorph(WordEntryDetail[] details) => 
        details[0].Morphs[0] is "po:pronoun" or "po:preposition" or "po:determiner" or "po:conjunction"; 
}