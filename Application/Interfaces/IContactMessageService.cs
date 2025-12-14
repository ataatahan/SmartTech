using Application.DTOs.ContactMessageDTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IContactMessageService
    {
        Task AddAsync(CreateContactMessageDto dto);
        Task<IEnumerable<ContactMessageDto>> GetAllAsync();
        Task<ContactMessageDto?> GetByIdAsync(int id);
        Task MarkAsReadAsync(int id);
        Task<int> GetUnreadCountAsync();
    }
}
