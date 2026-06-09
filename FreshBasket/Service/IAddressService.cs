using FreshBasket.Dto;

namespace FreshBasket.Service
{
    public interface IAddressService
    {
        Task<AddressResDto>
            CreateAddressAsync(
                AddressReqDto dto);

        Task<IEnumerable<AddressResDto>>
            GetAllAddressesAsync();

        Task<AddressResDto>
            GetAddressByIdAsync(
                long addressId);

        Task DeleteAddressAsync(
            long addressId);
    }
}