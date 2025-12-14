using Domain.Commons;

namespace Domain.Entities
{
    public class ContactMessage : BaseEntity
    {
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string Subject { get; private set; }
        public string Message { get; private set; }
        public bool IsRead { get; private set; } = false;
        public DateTime? ReadDate { get; private set; }

        public ContactMessage()
        {
        }

        public ContactMessage(string name, string email, string subject, string message)
        {
            Name = name;
            Email = email;
            Subject = subject;
            Message = message;
        }

        public void MarkAsRead()
        {
            if (!IsRead)
            {
                IsRead = true;
                ReadDate = DateTime.Now;
                UpdateDate = DateTime.Now;
            }
        }
    }
}
