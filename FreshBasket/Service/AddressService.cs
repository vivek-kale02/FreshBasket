using FreshBasket.Dto;
using FreshBasket.Models;
using FreshBasket.Repositories;
using FreshBasket.Security;

namespace FreshBasket.Service
{
    public class AddressService
        : IAddressService
    {
        private readonly IUserRepository _userRepo;

        private readonly IAddressRepository _addressRepo;

        private readonly CurrentUserService
            _currentUserService;

        public AddressService(
            IUserRepository userRepo,
            IAddressRepository addressRepo,
            CurrentUserService currentUserService)
        {
            _userRepo = userRepo;
            _addressRepo = addressRepo;
            _currentUserService =
                currentUserService;
        }

        public async Task<AddressResDto>
            CreateAddressAsync(
                AddressReqDto dto)
        {
            long userId =
                _currentUserService
                    .GetCurrentUserId();

            User? user =
                await _userRepo
                    .GetByIdAsync(userId);

            if (user == null)
            {
                throw new Exception(
                    "User not found");
            }

            Address address = new()
            {
                AddressLine = dto.AddressLine,
                City = dto.City,
                State = dto.State,
                Pincode = dto.Pincode,
                Country = dto.Country,
                IsDefault = dto.IsDefault,
                UserId = user.Id,
                User = user
            };

            await _addressRepo
                .AddAsync(address);

            await _addressRepo
                .SaveChangesAsync();

            return Map(address);
        }

        public async Task<
            IEnumerable<AddressResDto>>
            GetAllAddressesAsync()
        {
            long userId =
                _currentUserService
                    .GetCurrentUserId();

            var addresses =
                await _addressRepo
                    .GetByUserIdAsync(
                        userId);

            return addresses
                .Select(Map);
        }

        public async Task<AddressResDto>
            GetAddressByIdAsync(
                long addressId)
        {
            long userId =
                _currentUserService
                    .GetCurrentUserId();

            var addresses =
                await _addressRepo
                    .GetByUserIdAsync(
                        userId);

            Address? address =
                addresses.FirstOrDefault(
                    a => a.Id == addressId);

            
            if (address == null)
            {
                throw new Exception(
                    "Address not found");
            }
            return Map(address);
        }

        public async Task
            DeleteAddressAsync(
                long addressId)
        {
            long userId =
                _currentUserService
                    .GetCurrentUserId();

            var addresses =
                await _addressRepo
                    .GetByUserIdAsync(
                        userId);

            Address? address =
                addresses.FirstOrDefault(
                    a => a.Id == addressId);

            if (address == null)
            {
                throw new Exception(
                    "Address not found");
            }

            await _addressRepo
                .DeleteAsync(address);

            await _addressRepo
                .SaveChangesAsync();
        }

        private static AddressResDto
            Map(Address address)
        {
            return new AddressResDto
            {
                Id = address.Id,
                AddressLine = address.AddressLine,
                City = address.City,
                State = address.State,
                Pincode = address.Pincode,
                Country = address.Country,
                IsDefault = address.IsDefault
            };
        }
    }
}