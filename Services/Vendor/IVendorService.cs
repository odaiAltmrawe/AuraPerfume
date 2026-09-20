using AuraPerfume.Models;

namespace AuraPerfume.Services.Vendor
{
    public interface IVendorService
    {
        public Task<bool> CreateNewVendor(VendorProfile vendor);
        public Task<VendorProfile>GetVendorProfileAsyncById(String Id);




    }
}
