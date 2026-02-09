using ContactManager.Models;

namespace ContactManager.Interfaces
{
    public interface IContactRepository
    {
        Task DeleteContact(Guid id);
        Task<List<Contact>> GetAllContacts(CancellationToken ct);
        Task SaveContacts(List<Contact> toInsert, CancellationToken ct);
        Task UpdateContact(Contact contect);
    }
}
