using SR3Decker.Avalonia.Services.Rulebook;
using SR3Decker.Data.Books;

namespace SR3Decker.Database.Test;

/// <summary>Plan P7.8 — clickable rulebook citations.</summary>
public sealed class RulebookLinkServiceTests
{
    [Fact]
    public void HasLink_Is_False_For_Null_Reference()
    {
        var service = new RulebookLinkService();
        Assert.False(service.HasLink(null));
    }

    [Fact]
    public void HasLink_Is_False_For_Unknown_Abbreviation()
    {
        var service = new RulebookLinkService();
        var reference = new BookReference("totally-made-up", 42);

        Assert.False(service.HasLink(reference));
    }

    [Fact]
    public void HasLink_Is_True_For_Known_Abbreviation_When_Pdf_Present()
    {
        var service = new RulebookLinkService();
        var reference = new BookReference("sr3", 215);

        // The rulebook PDFs ship under docs/ at the repo root. The service walks up from
        // the test output dir to find them, so this must be true in a dev checkout.
        Assert.True(service.HasLink(reference),
            "Expected sr3 rulebook PDF to be discoverable under docs/ from the test binaries.");
    }

    [Fact]
    public void Open_Throws_For_Unknown_Abbreviation()
    {
        var service = new RulebookLinkService();
        var reference = new BookReference("nope", 1);

        Assert.Throws<InvalidOperationException>(() => service.Open(reference));
    }
}
