using Application.DTOs.ContactMessageDTOs;
using Application.Exceptions;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.UnitOfWorks;

namespace Application.Services
{
    public class ContactMessageManager : IContactMessageService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ContactMessageManager(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task AddAsync(CreateContactMessageDto dto)
        {
            var contactMessage = new ContactMessage(dto.Name, dto.Email, dto.Subject, dto.Message);
            await _unitOfWork.ContactMessageRepository.AddAsync(contactMessage);
            await _unitOfWork.SaveChangesAscyn();
        }

        public async Task<IEnumerable<ContactMessageDto>> GetAllAsync()
        {
            var messages = await _unitOfWork.ContactMessageRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ContactMessageDto>>(messages.OrderByDescending(m => m.CreatedDate));
        }

        public async Task<ContactMessageDto?> GetByIdAsync(int id)
        {
            var message = await _unitOfWork.ContactMessageRepository.GetByIdAsync(id);
            if (message == null)
                throw new NotFoundException($"Mesaj bulunamadı. (id: {id})");

            return _mapper.Map<ContactMessageDto?>(message);
        }

        public async Task MarkAsReadAsync(int id)
        {
            var message = await _unitOfWork.ContactMessageRepository.GetByIdAsync(id);
            if (message == null)
                throw new NotFoundException($"Mesaj bulunamadı. (id: {id})");

            message.MarkAsRead();
            _unitOfWork.ContactMessageRepository.Update(message);
            await _unitOfWork.SaveChangesAscyn();
        }

        public async Task<int> GetUnreadCountAsync()
        {
            var unreadMessages = await _unitOfWork.ContactMessageRepository.FindConditionAsync(m => !m.IsRead);
            return unreadMessages.Count();
        }
    }
}
