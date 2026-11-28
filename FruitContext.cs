using Microsoft.EntityFrameworkCore;

public class FruitContext(DbContextOptions<FruitContext> options) : DbContext(options)
{
    public virtual DbSet<Fruit> Fruits { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Fruit>().
            HasData(
                new Fruit
                {
                    Id = 1,
                    Name = "Apple",
                    Description = "A delicious fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "Belgium"
                },
                new Fruit
                {
                    Id = 2,
                    Name = "Banana",
                    Description = "A yellow fruit. It's good for you!",
                    Instock = false,
                    Price = 0.99,
                    Origin = "Africa"
                },
                new Fruit
                {
                    Id = 3,
                    Name = "Orange",
                    Description = "A round fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "Spain"
                },
                new Fruit
                {
                    Id = 4,
                    Name = "Pear",
                    Description = "A sweet green fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "Belgium"
                },
                new Fruit
                {
                    Id = 5,
                    Name = "Strawberry",
                    Description = "A small red fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "Spain"
                },
                new Fruit
                {
                    Id = 6,
                    Name = "Grapes",
                    Description = "A bunch of small fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "Italy"
                },
                new Fruit
                {
                    Id = 7,
                    Name = "Pineapple",
                    Description = "A tropical fruit. It's good for you!",
                    Instock = false,
                    Price = 0.99,
                    Origin = "Costa Rica"
                },
                new Fruit
                {
                    Id = 8,
                    Name = "Mango",
                    Description = "A sweet tropical fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "India"
                },
                new Fruit
                {
                    Id = 9,
                    Name = "Kiwi",
                    Description = "A small fuzzy fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "New Zealand"
                },
                new Fruit
                {
                    Id = 10,
                    Name = "Papaya",
                    Description = "An orange tropical fruit. It's good for you!",
                    Instock = false,
                    Price = 0.99,
                    Origin = "Mexico"
                },
                new Fruit
                {
                    Id = 11,
                    Name = "Cherry",
                    Description = "A tiny red fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "Turkey"
                },
                new Fruit
                {
                    Id = 12,
                    Name = "Blueberry",
                    Description = "A small blue fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "Canada"
                },
                new Fruit
                {
                    Id = 13,
                    Name = "Watermelon",
                    Description = "A large juicy fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "Brazil"
                },
                new Fruit
                {
                    Id = 14,
                    Name = "Peach",
                    Description = "A soft sweet fruit. It's good for you!",
                    Instock = false,
                    Price = 0.99,
                    Origin = "Spain"
                },
                new Fruit
                {
                    Id = 15,
                    Name = "Plum",
                    Description = "A purple stone fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "France"
                },
                new Fruit
                {
                    Id = 16,
                    Name = "Coconut",
                    Description = "A hard shelled tropical fruit. It's good for you!",
                    Instock = false,
                    Price = 0.99,
                    Origin = "Philippines"
                },
                new Fruit
                {
                    Id = 17,
                    Name = "Lemon",
                    Description = "A sour yellow fruit. It's good for you!",
                    Instock = true,
                    Price = 0.99,
                    Origin = "Italy"
                }
            );
    }
}
