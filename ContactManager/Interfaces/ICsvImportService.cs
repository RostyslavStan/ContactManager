using ContactManager.ViewModels;

namespace ContactManager.Interfaces
{
    public interface ICsvImportService
    {
        Task<ImportResultDto> Import(Stream csvStream, CancellationToken ct = default);
    }
}
