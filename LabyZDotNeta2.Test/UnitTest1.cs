
namespace LabyZDotNeta2.Test
{
    public class UnitTest1
    {
        [Fact]
        public async Task Fruit_ProperFormat_ShouldStartWithFruitAsync()
        {
            UsdCourse.Current = await UsdCourse.GetUsdCourseAsync();
            var fruit = new Fruit { Name = "Apple" };
            var result = fruit.ToString();
            Assert.StartsWith("Fruit", result);
        }

        [Fact]
        public void Fruit_ProperFormatAsync()
        {
            UsdCourse.Current = 1.0m;
            var fruit = new Fruit { Name = "Orange", IsSweet = true, Price = 4.00m };
            var result = fruit.ToString();
            Assert.Equal("Fruit Name=Orange, IsSweet=True, Price=4,00 zł, UsdPrice=$4.00 USD", result);
        }

        [Fact]
        public void Fruit_Create()
        {
            List<Fruit> fruits = new List<Fruit>();
            HashSet<string> names = new HashSet<string>();
            for (int i=0; i<20; i++)
            {
                var fruit = Fruit.Create();
                names.Add(fruit.Name);
            }
            Assert.True(names.Count > 1);
        }
    }
}
