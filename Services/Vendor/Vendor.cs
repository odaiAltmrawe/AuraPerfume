using AuraPerfume.Database;
using AuraPerfume.Models;
using Microsoft.EntityFrameworkCore;

namespace AuraPerfume.Services.Vendor
{
    public class Vendor : IVendorService
    {

        AppDbContext _context; 

        public Vendor(AppDbContext context) {

            _context = context;
        }

        public async Task<bool> CreateNewVendor(VendorProfile vendor)
        {

            if(vendor is not null)
            {
                _context.VendorProfiles.Add(vendor);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<VendorProfile?> GetVendorProfileAsyncById(string Id)
        {
            VendorProfile? vendor = await _context.VendorProfiles.SingleOrDefaultAsync(v => v.Id == Id);
            return vendor;
        }
    }
}
