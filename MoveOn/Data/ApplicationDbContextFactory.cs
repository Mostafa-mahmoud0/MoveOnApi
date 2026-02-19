
namespace MoveOn.Data
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer("Server=db41979.public.databaseasp.net;Database=db41979;User Id=db41979;Password=e#6X4P%jNq8_;Encrypt=False;MultipleActiveResultSets=True;");
            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
