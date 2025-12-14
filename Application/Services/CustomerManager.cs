using Application.DTOs.UserDTOs;
using Application.Exceptions;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.UnitOfWorks;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CustomerManager : ICustomerService
    {
        private readonly UserManager<Customer> _userManager;
        private readonly SignInManager<Customer> _signInManager;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public CustomerManager(
            UserManager<Customer> userManager,
            SignInManager<Customer> signInManager,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> RegisterAsync(CreateUserDto dto)
        {
            var user = _mapper.Map<Customer>(dto);
            user.UserName = dto.UserName;

            // Aynı e-mail var mı kontrol et
            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing is not null)
                throw new ValidationException(new Dictionary<string, string[]>
                {
                    { "Email", new[] { "Bu e-posta adresi zaten kullanılmakta." } }
                });

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                throw new ValidationException(result.Errors
                    .GroupBy(e => e.Code)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.Description).ToArray()));
            }

            // Varsayılan rol ataması (boş ise Customer)
            var roleName = string.IsNullOrWhiteSpace(dto.Role) ? "Customer" : dto.Role.Trim();
            var roleResult = await _userManager.AddToRoleAsync(user, roleName);
            if (!roleResult.Succeeded)
                throw new Exceptions.ApplicationException("Kullanıcı rolü atanamadı.");

            return user.Id;
        }

        public async Task<UserDto?> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new NotFoundException("Kullanıcı bulunamadı.");

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!result.Succeeded)
                throw new Exceptions.ApplicationException("Şifre hatalı.");

            return _mapper.Map<UserDto>(user);
        }

        public async Task UpdateAsync(UpdateUserDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.Id.ToString());
            if (user == null)
                throw new NotFoundException("Kullanıcı bulunamadı.");

            // FullName güncelle - her zaman güncelle (boş olsa bile)
            user.FullName = dto.FullName ?? string.Empty;

            // Email güncelle
            if (!string.IsNullOrWhiteSpace(dto.Email) && user.Email != dto.Email)
            {
                var oldEmail = user.Email;
                var setEmailResult = await _userManager.SetEmailAsync(user, dto.Email);
                if (!setEmailResult.Succeeded)
                {
                    var errors = string.Join(", ", setEmailResult.Errors.Select(e => e.Description));
                    throw new Exceptions.ApplicationException($"E-posta güncellenemedi: {errors}");
                }

                // Email değiştiyse ve UserName eski email ile aynıysa, UserName'i de yeni email ile güncelle
                if (user.UserName == oldEmail)
                {
                    var setUserNameResult = await _userManager.SetUserNameAsync(user, dto.Email);
                    if (!setUserNameResult.Succeeded)
                    {
                        var errors = string.Join(", ", setUserNameResult.Errors.Select(e => e.Description));
                        throw new Exceptions.ApplicationException($"Kullanıcı adı güncellenemedi: {errors}");
                    }
                }
            }

            // PhoneNumber güncelle
            var newPhoneNumber = dto.PhoneNumber ?? string.Empty;
            var currentPhoneNumber = user.PhoneNumber ?? string.Empty;
            if (newPhoneNumber != currentPhoneNumber)
            {
                var setPhoneResult = await _userManager.SetPhoneNumberAsync(user, newPhoneNumber);
                if (!setPhoneResult.Succeeded)
                {
                    var errors = string.Join(", ", setPhoneResult.Errors.Select(e => e.Description));
                    throw new Exceptions.ApplicationException($"Telefon numarası güncellenemedi: {errors}");
                }
            }

            // UserName güncelle (eğer değiştirilmek isteniyorsa ve email'den farklıysa)
            if (!string.IsNullOrWhiteSpace(dto.UserName) && user.UserName != dto.UserName && user.Email != dto.UserName)
            {
                var setUserNameResult = await _userManager.SetUserNameAsync(user, dto.UserName);
                if (!setUserNameResult.Succeeded)
                {
                    var errors = string.Join(", ", setUserNameResult.Errors.Select(e => e.Description));
                    throw new Exceptions.ApplicationException($"Kullanıcı adı güncellenemedi: {errors}");
                }
            }

            // UpdateDate'i güncelle
            user.UpdateDate = DateTime.Now;

            // Tüm değişiklikleri veritabanına kaydet
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                var errors = string.Join(", ", updateResult.Errors.Select(e => e.Description));
                throw new Exceptions.ApplicationException($"Kullanıcı güncellenemedi: {errors}");
            }

            // FullName ve UpdateDate gibi custom property'leri kaydet
            // UserManager.UpdateAsync custom property'leri güncellemeyebilir
            // Bu yüzden CustomerRepository üzerinden güncelliyoruz
            _unitOfWork.CustomerRepository.Update(user);
            await _unitOfWork.SaveChangesAscyn();

            // Rol güncelleme (tek ana rol kabul ediyoruz)
            if (!string.IsNullOrWhiteSpace(dto.Role))
            {
                var currentRoles = await _userManager.GetRolesAsync(user);
                var newRole = dto.Role.Trim();

                // Mevcut tüm rolleri kaldır (yeni rol dışındakileri)
                var rolesToRemove = currentRoles.Where(r => r != newRole).ToList();
                if (rolesToRemove.Any())
                {
                    var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
                    if (!removeResult.Succeeded)
                        throw new Exceptions.ApplicationException("Kullanıcı rolleri güncellenemedi.");
                }

                // Yeni rol yoksa ekle
                if (!currentRoles.Contains(newRole))
                {
                    var addResult = await _userManager.AddToRoleAsync(user, newRole);
                    if (!addResult.Succeeded)
                        throw new Exceptions.ApplicationException("Kullanıcı rolü güncellenemedi.");
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                throw new NotFoundException("Kullanıcı bulunamadı.");

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                throw new Exceptions.ApplicationException("Kullanıcı silinemedi.");
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = _userManager.Users.Where(u => !u.IsDeleted).ToList();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<List<UserListDto>> GetAllUsersAsync()
        {
            var users = _userManager.Users.Where(u => !u.IsDeleted).ToList();
            var list = new List<UserListDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                list.Add(new UserListDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Role = roles.FirstOrDefault() ?? "Yok"
                });
            }

            return list;
        }

        public async Task<List<UserListDto>> GetDeletedUsersAsync()
        {
            var users = _userManager.Users.Where(u => u.IsDeleted).ToList();
            var list = new List<UserListDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                list.Add(new UserListDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Role = roles.FirstOrDefault() ?? "Yok"
                });
            }

            return list;
        }

        public async Task SoftDeleteAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                throw new NotFoundException("Kullanıcı bulunamadı.");

            user.SoftDelete();
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new Exceptions.ApplicationException("Kullanıcı silinemedi.");
        }

        public async Task RestoreAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                throw new NotFoundException("Kullanıcı bulunamadı.");

            user.Restore();
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new Exceptions.ApplicationException("Kullanıcı geri alınamadı.");
        }

        public async Task<List<UserListDto>> GetUsersByRolesAsync(List<string> roles)
        {
            var users = _userManager.Users.ToList();
            var filteredList = new List<UserListDto>();

            foreach (var user in users)
            {
                var userRoles = await _userManager.GetRolesAsync(user);
                var role = userRoles.FirstOrDefault();

                if (role != null && roles.Contains(role))
                {
                    filteredList.Add(new UserListDto
                    {
                        Id = user.Id,
                        UserName = user.UserName,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        Role = role
                    });
                }
            }

            return filteredList;
        }
    }
}

