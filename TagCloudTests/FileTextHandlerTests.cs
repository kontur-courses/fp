using System.Text;
using MyStemWrapper;
using TagCloud.Excluders;
using TagCloud.TextHandlers;
using TagCloud.WordFilters;
using TagCloudTests.TestData;

namespace TagCloudTests;

public class FileTextHandlerTests
{
    private FileTextHandler handler;

    [TestCaseSource(typeof(FileTextHandlerTestData), nameof(FileTextHandlerTestData.Data))]
    public void Handle(string input, Dictionary<string,int> output)
    {
        var mystem = new MyStem();
        mystem.Parameters = "-lig";
        handler = new FileTextHandler(new MemoryStream(Encoding.UTF8.GetBytes(input)), new MyStemWordFilter(mystem));
        handler.Handle()
            .GetValueOrThrow()
            .Should()
            .BeEquivalentTo(output);
    }
} 