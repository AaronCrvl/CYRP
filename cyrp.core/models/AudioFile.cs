namespace Cyrp.Core.Models;

public sealed record AudioFile(string FileName, string ContentType, long Length, Func<Stream> OpenReadStream);
