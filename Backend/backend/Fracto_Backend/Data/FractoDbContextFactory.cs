using Microsoft.EntityFrameworkCore;
 using Microsoft.EntityFrameworkCore.Design;

 public class FractoDbContextFactory : IDesignTimeDbContextFactory<FractoDbContext>
 {
     public FractoDbContext CreateDbContext(string[] args)
     {
         var optionsBuilder = new DbContextOptionsBuilder<FractoDbContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=FractoDB;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=true");
         return new FractoDbContext(optionsBuilder.Options);
     }
 }