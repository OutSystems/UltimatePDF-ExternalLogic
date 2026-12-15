using OutSystems.UltimatePDF_ExternalLogic.Structures;
using OutSystems.UltimatePDF_ExternalLogic.Utils;

namespace OutSystems.UltimatePDF_ExternalLogic.UnitTests;

public class PdfOptionsFactoryTests {

    [Fact]
    public void Create_Default_IsUntaggedWithoutOutline() {
        // Act
        var options = PdfOptionsFactory.Create();

        // Assert
        Assert.False(options.Tagged);
        Assert.False(options.Outline);
    }

    [Fact]
    public void Create_TaggedRequested_IsTaggedWithoutOutline() {
        // Act
        var options = PdfOptionsFactory.Create(tagged: true);

        // Assert
        Assert.True(options.Tagged);
        Assert.False(options.Outline);
    }

    [Fact]
    public void Create_DefaultPaper_IsUntagged() {
        // Arrange — a Paper built without TaggedPDF, as existing callers do
        var paper = new Paper();

        // Act
        var options = PdfOptionsFactory.Create(paper.TaggedPDF);

        // Assert
        Assert.False(options.Tagged);
    }

    [Fact]
    public void Create_KeepsExistingPrintDefaults() {
        // Act
        var options = PdfOptionsFactory.Create();

        // Assert
        Assert.True(options.OmitBackground);
        Assert.True(options.PrintBackground);
        Assert.True(options.PreferCSSPageSize);
    }

    [Fact]
    public void Create_ReturnsIndependentInstances() {
        // Arrange — callers mutate options (custom paper/margins), so instances must not be shared
        var first = PdfOptionsFactory.Create();

        // Act
        first.PreferCSSPageSize = false;
        var second = PdfOptionsFactory.Create();

        // Assert
        Assert.True(second.PreferCSSPageSize);
    }
}
