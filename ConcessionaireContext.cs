using Microsoft.EntityFrameworkCore;

public class Car
{
    public int Id { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? Color { get; set; }
    public string? Year { get; set; }
    public DateTime SoldDate { get; set; }
}

public class CarContext : DbContext
{
    public DbSet<Car> Cars { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer(@"
            Server=DESKTOP-GBB4BM0;
            Database=Concessionaire;
            Trusted_Connection=True;
            TrustServerCertificate=True;
        ");
}