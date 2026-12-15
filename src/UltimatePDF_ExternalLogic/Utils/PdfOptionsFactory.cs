using PuppeteerSharp;

namespace OutSystems.UltimatePDF_ExternalLogic.Utils;

/// <summary>
/// Builds the PdfOptions used for every Chromium print in this library.
/// </summary>
internal static class PdfOptionsFactory {

    /// <summary>
    /// Creates print options, with tagged (accessible) output only when requested.
    /// </summary>
    /// <param name="tagged">Whether Chromium should generate a tagged PDF (see <see cref="Structures.Paper.TaggedPDF"/>).</param>
    /// <remarks>
    /// PuppeteerSharp defaults <see cref="PdfOptions.Tagged"/> to true, so Chromium writes one
    /// structure element per DOM node. On OutSystems screens those are almost all /NonStruct
    /// (plain divs), yet PDFsharp re-saves each one as an uncompressed object with its own xref
    /// entry (~100 bytes per DOM node), which made up ~60% of a typical generated invoice.
    /// Outline stays off because enabling it forces tagging regardless of <paramref name="tagged"/>.
    /// </remarks>
    public static PdfOptions Create(bool tagged = false) {
        return new PdfOptions() {
            OmitBackground = true,
            PrintBackground = true,
            PreferCSSPageSize = true,
            Tagged = tagged,
            Outline = false,
        };
    }
}
