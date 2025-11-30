using UglyToad.PdfPig;

public class PdfService
{
    public async Task<string> ExtractText(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        using var pdf = PdfDocument.Open(stream);

        var all = "";
        foreach (var page in pdf.GetPages())
            all += page.Text;

        return all;
    }
}
