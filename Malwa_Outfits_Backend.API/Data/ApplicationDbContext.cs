using Microsoft.EntityFrameworkCore;

namespace Malwa_Outfits_Backend.API.Data
{
    public class ApplicationDbContext : DbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
               : base(options)
        {
        }
    }


}
