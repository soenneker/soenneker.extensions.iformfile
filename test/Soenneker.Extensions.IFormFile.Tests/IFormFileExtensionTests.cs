using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.IFormFile.Tests;

public class IFormFileExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public async System.Threading.Tasks.Task Copy_respects_offsets_and_rewinds(System.Threading.CancellationToken cancellationToken)
    {
        using var source = new System.IO.MemoryStream([1, 2, 3, 4]);
        var file = new Microsoft.AspNetCore.Http.FormFile(source, 1, 2, "file", "example");
        using var copy = await file.ToMemoryStream(cancellationToken);
        if (copy.Position != 0 || copy.Length != 2 || copy.ReadByte() != 2 || copy.ReadByte() != 3)
            throw new System.InvalidOperationException();
    }
}
