using System;
using System.IO;
using NUnit.Framework;
using ardat11_Localization;

public class TranslationTests
{
    private static readonly string[] Codes = { "en", "tr" };
    private const string Valid = "Key,en,tr\nplay,Play,Oyna";

    private static TranslationTable Read(params string[] sheets) =>
        new TranslationTable(Codes, "en", sheets);

    [Test]
    public void MultilineCellsSurviveMergeAndReload()
    {
        var table = Read("\uFEFFKey,en,tr\r\nhello,\"Hello, \"\"Ada\"\"\r\nWelcome!\",Selam\r\n");
        var loaded = Read(table.ToCsv());
        Assert.AreEqual("Hello, \"Ada\"\r\nWelcome!", loaded.Localize("hello", "en"));
        Assert.AreEqual("Selam", loaded.Localize("hello", "tr"));
    }

    [TestCase("Key,tr,en\nplay,Oyna,Play", "Key,en,tr\nquit,Quit,Çık")]
    [TestCase("Key,English,Turkish\nplay,Play,Oyna", "Key,Turkish,English\nquit,Çık,Quit")]
    public void MatchesReorderedColumns(string first, string second)
    {
        var table = Read(first, second);
        Assert.AreEqual("Oyna", table.Localize("play", "tr"));
        Assert.AreEqual("Quit", table.Localize("quit", "en"));
    }

    [Test]
    public void FallsBackForMissingColumnEmptyCellAndUnsupportedLanguage()
    {
        var table = Read("Key,en,tr\na,First\nb,Second,\nc,,");
        Assert.AreEqual("First", table.Localize("a", "tr"));
        Assert.AreEqual("Second", table.Localize("b", "tr"));
        Assert.AreEqual("First", table.Localize("a", "de"));
        Assert.AreEqual("MISSING_c", table.Localize("c", "en"));
        Assert.AreEqual("MISSING_x", table.Localize("x", "en"));
    }

    [TestCase("")]
    [TestCase("Key,en,tr")]
    [TestCase("Key,en,tr\nx,\"unfinished,y")]
    [TestCase("Key,en,tr\nx,\"a\"b,y")]
    [TestCase("Key,en,tr\nx,b\"ad,y")]
    [TestCase("Key,en,tr\nx,a,b,c")]
    [TestCase("Key,tr,TR\nx,a,b")]
    [TestCase("Key,en,de\nx,a,b")]
    [TestCase("Key,en,tr\n,a,b")]
    [TestCase("<html>Login</html>")]
    [TestCase(Valid)]
    public void RejectsInvalidOrDuplicateSheet(string second)
    {
        var error = Assert.Throws<FormatException>(() => Read(Valid, second));
        StringAssert.Contains("Sheet 2", error.Message);
    }

    [Test]
    public void RejectsInvalidConfiguration()
    {
        Assert.Throws<FormatException>(() => new TranslationTable(Codes, "de", new[] { Valid }));
        Assert.Throws<FormatException>(() => new TranslationTable(new[] { "en", "EN" }, "en", new[] { Valid }));
        Assert.Throws<FormatException>(() => Read());
    }

    [Test]
    public void SyncPreservesPreviousFileUntilAllSheetsAreValid()
    {
        string dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        string file = Path.Combine(dir, "Data.txt");
        try
        {
            SheetSync.Save(dir, "Data", Codes, "en", new[] { Valid }, 1);
            string previous = File.ReadAllText(file);
            Assert.Throws<InvalidOperationException>(() =>
                SheetSync.Save(dir, "Data", Codes, "en", new[] { Valid }, 2));
            Assert.AreEqual(previous, File.ReadAllText(file));
            Assert.Throws<FormatException>(() =>
                SheetSync.Save(dir, "Data", Codes, "en", new[] { Valid, "bad" }, 2));
            Assert.AreEqual(previous, File.ReadAllText(file));
            SheetSync.Save(dir, "Data", Codes, "en", new[] { Valid, "Key,tr,en\nquit,Çık,Quit" }, 2);
            Assert.AreEqual("Çık", Read(File.ReadAllText(file)).Localize("quit", "tr"));
            Assert.AreEqual(1, Directory.GetFiles(dir).Length);
        }
        finally
        {
            if (File.Exists(file)) File.Delete(file);
            if (Directory.Exists(dir)) Directory.Delete(dir);
        }
    }

    [Test]
    public void LanguageCodesIgnoreSurroundingWhitespaceAndCase()
    {
        var table = new TranslationTable(Codes, " TR ", new[] { Valid });
        Assert.AreEqual("tr", table.ResolveLanguage("unknown"));
        Assert.AreEqual("en", table.ResolveLanguage(" EN "));
        Assert.AreEqual("Oyna", table.Localize("play", null));
        Assert.AreEqual("Play", table.Localize("play", " EN "));
    }
}
