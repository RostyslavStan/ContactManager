using ContactManager.Models;

namespace ContactManager.ViewModels
{
    public class ContactsIndexVm
    {
        public List<Contact> Contacts { get; set; } = new();
        public ImportResultDto? ImportResult { get; set; }
    }
}
