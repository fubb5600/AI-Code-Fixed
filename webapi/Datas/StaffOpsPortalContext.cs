using Microsoft.EntityFrameworkCore;

namespace webapi.Datas
{
    public class StaffOpsPortalContext : DbContext
    {
        public StaffOpsPortalContext(DbContextOptions<StaffOpsPortalContext> options) : base(options) { }

    }
}
