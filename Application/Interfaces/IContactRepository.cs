using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMSApp.Application.DTOs;
using CMSApp.Core.Entities;
using Task = System.Threading.Tasks.Task;

namespace CMSApp.Application.Interfaces
{
    public interface IContactRepository
    {
        Task<IEnumerable<Contact>> GetAllContactsAsync();
        Task<string> GetContactByIdAsJSONAsync(int id);
        Task<IReadOnlyCollection<OpportunityDTO>> GetOpportunitiesForContactAsync(int contactId);
    }
}
