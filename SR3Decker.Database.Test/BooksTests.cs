using SR3Decker.Data.Books;
using SR3Decker.Database.Books;

namespace SR3Decker.Database.Test;

public sealed class BooksTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public BooksTests(DatabaseFixture fixture) => _fixture = fixture;

    [Fact]
    public void All_Loads_Fifty_Books()
    {
        var repo = new BookRepository(_fixture.OptionsSnapshot);

        Assert.Equal(50, repo.All.Count);
        Assert.All(repo.All, b =>
        {
            Assert.False(string.IsNullOrWhiteSpace(b.Abbreviation));
            Assert.False(string.IsNullOrWhiteSpace(b.Title));
        });
    }

    [Theory]
    [InlineData("sr3", "Shadowrun 3rd ed")]
    [InlineData("mat", "Matrix")]
    [InlineData("mm", "Man and Machine")]
    [InlineData("cc", "Cannon Companion")]
    [InlineData("mits", "Magic in the Shadows")]
    public void Known_Abbreviations_Resolve_To_Expected_Titles(string abbr, string expectedTitle)
    {
        var repo = new BookRepository(_fixture.OptionsSnapshot);
        var book = repo.GetByAbbreviation(abbr);

        Assert.NotNull(book);
        Assert.Equal(expectedTitle, book!.Title);
    }

    [Fact]
    public void DefaultBooks_Include_Core_And_Matrix()
    {
        var repo = new BookRepository(_fixture.OptionsSnapshot);
        var defaults = repo.DefaultBooks().Select(b => b.Abbreviation).ToList();

        Assert.Contains("sr3", defaults);
        Assert.Contains("mat", defaults);
    }

    [Fact]
    public void Format_Expands_Abbreviation_To_Full_Title()
    {
        var repo = new BookRepository(_fixture.OptionsSnapshot);
        var formatted = repo.Format(new BookReference("sr3", 215));

        Assert.Equal("Shadowrun 3rd ed p.215", formatted);
    }

    [Fact]
    public void Format_Falls_Back_To_Short_Form_For_Unknown_Abbreviation()
    {
        var repo = new BookRepository(_fixture.OptionsSnapshot);
        var formatted = repo.Format(new BookReference("nope", 10));

        Assert.Equal("nope p.10", formatted);
    }
}
