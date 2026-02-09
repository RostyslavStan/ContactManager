using ContactManager.Data;
using ContactManager.DTOs;
using ContactManager.Interfaces;
using ContactManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactManager.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _db;
        public ContactRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task SaveContacts(List<Contact> toInsert, CancellationToken ct)
        {
            _db.Contacts.AddRange(toInsert);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<List<Contact>> GetAllContacts(CancellationToken ct)
        {
            var contacts = await _db.Contacts
                .OrderBy(x => x.Name)
                .ToListAsync(ct);

            return contacts;
        }

        public async Task UpdateContact(Contact contect)
        {
            _db.Contacts.Attach(contect);
            _db.Entry(contect).State = EntityState.Modified;

            await _db.SaveChangesAsync();
        }

        public async Task DeleteContact(Guid id)
        {
            var contact = await _db.Contacts.FirstAsync(x => x.Id == id);
            if (contact != null)
            {
                _db.Contacts.Remove(contact);
                await _db.SaveChangesAsync();
            }
        }
    }
}
