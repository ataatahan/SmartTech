using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Persistance.Contracts
{
    public class ContactMessageRepository : EfRepository<ContactMessage>, IContactMessageRepository
    {
        public ContactMessageRepository(AppDbContext context) : base(context)
        {
        }
    }
}
