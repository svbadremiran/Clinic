using Microsoft.AspNetCore.Components.Forms;
using System;
using System.IO;
using System.Threading;

namespace Clinic.Client.Common;

public class CroppedBrowserFile(byte[] bytes, string contentType, string name) : IBrowserFile
{
    public string Name => name;
    public DateTimeOffset LastModified => DateTimeOffset.Now;
    public long Size => bytes.Length;
    public string ContentType => contentType;

    public Stream OpenReadStream(long maxAllowedSize = 5120000, CancellationToken cancellationToken = default)
    {
        if (bytes.Length > maxAllowedSize)
            throw new InvalidOperationException($"فایل بزرگتر از حد مجاز است. اندازه مجاز: {maxAllowedSize} بایت");
        return new MemoryStream(bytes);
    }
}
