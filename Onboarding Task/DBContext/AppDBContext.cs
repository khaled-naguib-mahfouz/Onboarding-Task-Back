namespace Onboarding_Task.DBContext
{
    public class AppDBContext: DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options): base(options) { }
        
        public DbSet<User> Users { get; set; }
        public DbSet<CountryCodes> CountryCodes { get; set; }
    }
}
