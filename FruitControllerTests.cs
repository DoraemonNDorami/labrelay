using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FruitStore.Controllers;
using FruitStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FruitStore.Tests
{
    /// <summary>
    /// Unit tests for <see cref="FruitController"/> using the EF Core in-memory provider.
    /// </summary>
    public class FruitControllerTests
    {
        private static FruitContext NewContext()
        {
            var options = new DbContextOptionsBuilder<FruitContext>()
                .UseInMemoryDatabase("FruitStoreTests")
                .Options;

            var context = new FruitContext(options);
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            return context;
        }

        [Fact]
        public async Task GetFruits_ReturnsEveryFruitInTheDatabase()
        {
            using var context = NewContext();
            var controller = new FruitController(context);

            var result = await controller.GetFruits();

            var fruits = Assert.IsAssignableFrom<IEnumerable<Fruit>>(result.Value);
            Assert.Equal(context.Fruits.Count(), fruits.Count());
            Assert.Equal(17, fruits.Count());
        }

        [Fact]
        public async Task GetFruit_WithValidId_ReturnsTheFruit()
        {
            using var context = NewContext();
            var controller = new FruitController(context);

            var result = await controller.GetFruit(1);

            Assert.NotNull(result.Value);
            Assert.Equal(1, result.Value.Id);
        }

        [Fact]
        public async Task GetFruit_WithInvalidId_ReturnsNoFruitMessage()
        {
            using var context = NewContext();
            var controller = new FruitController(context);

            var result = await controller.GetFruit(99);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal("No fruit with this id", ok.Value);
        }

        [Fact]
        public async Task PostFruit_AddsTheFruit()
        {
            using var context = NewContext();
            var controller = new FruitController(context);

            var fruit = new Fruit
            {
                Name = "Fig",
                Description = "A soft purple fruit.",
                Instock = true,
                Price = 1.25,
                Origin = "Turkey"
            };

            var result = await controller.PostFruit(fruit);

            Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(18, context.Fruits.Count());
            Assert.Contains(context.Fruits, f => f.Name == "Fig");
        }

        [Fact]
        public async Task DeleteFruit_RemovesTheFruit()
        {
            using var context = NewContext();
            var controller = new FruitController(context);

            var result = await controller.DeleteFruit(2);

            Assert.IsType<NoContentResult>(result);
            Assert.Equal(16, context.Fruits.Count());
        }
    }
}
