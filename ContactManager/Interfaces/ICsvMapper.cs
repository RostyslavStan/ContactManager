using ContactManager.DTOs;
using ContactManager.Models;

namespace ContactManager.Interfaces
{
    public interface ICsvMapper
    {
        bool TryMap(CsvRow row, out Contact contact, out string error);
    }
}
