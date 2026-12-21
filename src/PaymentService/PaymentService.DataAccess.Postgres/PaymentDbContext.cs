using Microsoft.EntityFrameworkCore;
using PaymentService.DataAccess.Postgres.Entities;

namespace PaymentService.DataAccess.Postgres;

public class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options)
    {

    }
//Cтрочка превратит класс Пэймент в таблицу в Postgres
    public DbSet<Payment> Payments {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.Id); //Ключ таблицы
            entity.Property(p => p.Amount).HasPrecision(18, 2);
        });
    }

}