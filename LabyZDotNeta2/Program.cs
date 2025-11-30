using LabyZDotNeta2;
using System.Linq;

List<Fruit> fruits = new List<Fruit>();
UsdCourse.Current = await UsdCourse.GetUsdCourseAsync();

for (int i=0; i<15; i++)
{
    fruits.Add(Fruit.Create());
}


foreach (var fruit in fruits)
{
    //Console.WriteLine($"Name: {fruit.Name}, IsSweet: {fruit.IsSweet}, Price: {fruit.Price}");
    Console.WriteLine(fruit.ToString());
}

Console.WriteLine("------------------------------------------------------------");

var filtrowane = fruits.Where(f => f.IsSweet);

foreach (var fruit in filtrowane)
{
    Console.WriteLine(fruit.ToString());
}

