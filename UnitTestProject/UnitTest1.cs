using System.Linq;
using RESTBottle.Models;
using Xunit;

namespace UnitTestProject
{
    public class UnitTest1
    {
        [Fact]
        public void Constructor_SeedsThreeBottles()
        {
            BottlesRepository repo = new BottlesRepository();
            var all = repo.Get(sortOrder: "descreption");
            Assert.Equal(3, all.Count());
        }

        [Fact]
        public void Add_AssignsIdAndAdds()
        {
            var repo = new BottlesRepository();
            var bottle = new Bottle { Volume = 100, Description = "Test" };
            var added = repo.Add(bottle);

            Assert.True(added.Id > 0);
            Assert.Equal(added, repo.GetById(added.Id));
            Assert.Contains(repo.Get(), b => b.Id == added.Id && b.Description == "Test");
        }

        [Fact]
        public void GetById_ReturnsNullForMissing()
        {
            var repo = new BottlesRepository();
            Assert.Null(repo.GetById(9999));
        }

        [Fact]
        public void Remove_RemovesExistingBottle()
        {
            var repo = new BottlesRepository();
            var added = repo.Add(new Bottle { Volume = 200, Description = "ToRemove" });
            var countBefore = repo.Get().Count();

            var removed = repo.Remove(added.Id);

            Assert.NotNull(removed);
            Assert.Equal(added.Id, removed!.Id);
            Assert.Null(repo.GetById(added.Id));
            Assert.Equal(countBefore - 1, repo.Get().Count());
        }

        [Fact]
        public void Update_UpdatesExistingBottle()
        {
            var repo = new BottlesRepository();
            var added = repo.Add(new Bottle { Volume = 250, Description = "Original" });

            var updatedData = new Bottle { Volume = 500, Description = "Updated" };
            var updated = repo.Update(added.Id, updatedData);

            Assert.NotNull(updated);
            Assert.Equal(added.Id, updated!.Id);
            Assert.Equal(500, updated.Volume);
            Assert.Equal("Updated", updated.Description);
        }
    }
}
