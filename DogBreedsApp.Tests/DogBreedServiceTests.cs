using DogBreedsApp.Data;
using DogBreedsApp.Models;
using DogBreedsApp.Services;
using DogBreedsApp.ViewModels;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DogBreedsApp.Tests
{
    public class DogBreedServiceTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);

            var group1 = new BreedGroup { Id = 1, Name = "Работни кучета", Description = "Силни и интелигентни" };
            var group2 = new BreedGroup { Id = 2, Name = "Ловни кучета", Description = "Енергични и верни" };
            var care1 = new CareRequirement
            {
                Id = 1,
                GroomingNeeds = "Средно",
                DailyExercise = "60 мин",
                TrainingEase = "Лесно",
                SpecialDietNotes = "Балансирана диета"
            };

            context.BreedGroups.AddRange(group1, group2);
            context.CareRequirements.Add(care1);

            context.DogBreeds.AddRange(
                new DogBreed { Id = 1, Name = "Немска овчарка", Origin = "Германия", ShortDescription = "Умно куче", AverageLifespanYears = 11, EnergyLevel = 5, ImageUrl = "/img/1.jpg", BreedGroupId = 1, CareRequirementId = 1 },
                new DogBreed { Id = 2, Name = "Голдън ретривър", Origin = "Шотландия", ShortDescription = "Семейно куче", AverageLifespanYears = 12, EnergyLevel = 4, ImageUrl = "/img/2.jpg", BreedGroupId = 2, CareRequirementId = 1 },
                new DogBreed { Id = 3, Name = "Лабрадор", Origin = "Канада", ShortDescription = "Приятелско куче", AverageLifespanYears = 12, EnergyLevel = 4, ImageUrl = "/img/3.jpg", BreedGroupId = 2, CareRequirementId = 1 },
                new DogBreed { Id = 4, Name = "Хъски", Origin = "Сибир", ShortDescription = "Издръжливо куче", AverageLifespanYears = 13, EnergyLevel = 5, ImageUrl = "/img/4.jpg", BreedGroupId = 1, CareRequirementId = 1 }
            );

            context.SaveChanges();
            return context;
        }

        [Fact]
        public async Task GetPagedBreedsAsync_ReturnsCorrectPageAndTotalPages()
        {
            using var context = GetInMemoryDbContext();
            var service = new DogBreedService(context);

            var page1 = await service.GetPagedBreedsAsync(page: 1, pageSize: 3);
            var page2 = await service.GetPagedBreedsAsync(page: 2, pageSize: 3);

            Assert.Equal(4, page1.TotalCount);
            Assert.Equal(2, page1.TotalPages);
            Assert.Equal(3, page1.Breeds.Count());
            Assert.Single(page2.Breeds);
            Assert.False(page1.HasPreviousPage);
            Assert.True(page1.HasNextPage);
            Assert.True(page2.HasPreviousPage);
            Assert.False(page2.HasNextPage);
        }

        [Fact]
        public async Task GetAllBreedsAsync_FiltersBySearchStringAndGroup()
        {
            using var context = GetInMemoryDbContext();
            var service = new DogBreedService(context);

            var result = await service.GetAllBreedsAsync(searchString: "ретривър", breedGroupId: 2);

            Assert.Single(result);
            Assert.Equal("Голдън ретривър", result.First().Name);
        }

        [Fact]
        public async Task CreateAndDeleteBreedAsync_WorksProperly()
        {
            using var context = GetInMemoryDbContext();
            var service = new DogBreedService(context);

            await service.CreateBreedAsync(new DogBreedFormViewModel
            {
                Name = "Бигъл",
                Origin = "Англия",
                ShortDescription = "Весело куче",
                AverageLifespanYears = 13,
                EnergyLevel = 4,
                ImageUrl = "/img/5.jpg",
                BreedGroupId = 2,
                CareRequirementId = 1
            });

            Assert.Equal(5, await context.DogBreeds.CountAsync());

            var created = await context.DogBreeds.FirstAsync(b => b.Name == "Бигъл");
            await service.DeleteBreedAsync(created.Id);

            Assert.Equal(4, await context.DogBreeds.CountAsync());
        }
    }
}
