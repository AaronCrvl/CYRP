using Cyrp.Core.Models;
using Cyrp.Core.Schemas;

namespace Cyrp.Core.Interfaces;

public interface IAudioAnalysisService
{
    Task<string> TranscribeAsync(AudioFile[] files, CancellationToken cancellationToken = default);
    Task<AudioAnalysis> AskingForDirections(string transcription, CancellationToken cancellationToken = default);
}
