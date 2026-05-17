using CMSApp.Core.Entities;

namespace CMSApp.Application.Interfaces
{
public interface IContactService
    {
        Task<IEnumerable<Contact>> GetAllContactsAsync();
        Task<string> GetContactByIdAsJSONAsync(int id);
    }
}
