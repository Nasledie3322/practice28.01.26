//task1
// int[] numbers = {1,2,3,4,5,6,7,8,9};

// var r = numbers.Where(n => n%2 ==0).OrderByDescending(n => n).Select(n => n * 10);
// System.Console.WriteLine(string.Join(", ", r));

//task2
// var w = new List<string>
// {
//     "apple", "banana", "pear", "kiwi", "apricot", "plum"
// };

// var r = w
// .Where(w => w.StartsWith("a"))
// .OrderBy(w => w.Length)
// .Select(w => new {Word = w, Length = w.Length});
// System.Console.WriteLine(string.Join(", ", r.Select(x => $"{x.Word} ({x.Length})" )));



var students = new List<Student>
{
    new Student { Id=1, FullName="Sayvali", Age=20, GPA=3.8 },
    new Student { Id=2, FullName="Gari", Age=16, GPA=3.9 },
    new Student { Id=3, FullName="Vali", Age=19, GPA=3.4 },
    new Student { Id=4, FullName="Ali", Age=30, GPA=3.7 }
};

//task3
// var e = students.Where(s => s.Age > 18 && s.GPA >= 3.5)
// .OrderByDescending(s => s.GPA)
// .Select(s => new {s.FullName, s.GPA});
// System.Console.WriteLine(string.Join(", ", e.Select(students => $"{students.FullName} ({students.GPA})")));



//task4
// var b = students
// .OrderByDescending(s => s.GPA)
// .Select(s => new {s.FullName, s.GPA})
// .FirstOrDefault();

// if(b != null)
// {
//     System.Console.WriteLine($"{b.FullName}, ({b.GPA})");
// }
// else
// {
//     System.Console.WriteLine("Spisok pust(Spiska holiay)");
// }


//task5
// var e = new 
// {
//   c = students.Count(),
//   a = students.Average(s => s.GPA),
//   minn = students.Min(s => s.GPA),
//   maxx= students.Max(s => s.GPA)
// };
// Console.WriteLine($"Count: {e.c},  Average GPA: {e.a},  Min: {e.minn},  Max: {e.maxx}");


//task6
// var e =new
// {
//     mladshe18= students.Count(s => s.Age < 18),
//     ay18to25 = students.Count(s => s.Age > 17 && s.Age < 26),
//     starshe25 = students.Count(s => s.Age > 25)
// };
// System.Console.WriteLine($"Mladshe 18 = {e.mladshe18}, Ay18to25 = {e.ay18to25}, Kaloni25 = {e.starshe25}");

//task7
// var citiesA = new[] { "Dushanbe", "Khujand", "Bokhtar" };
// var citiesB = new[] { "Khujand", "Istaravshan", "Dushanbe" };

// var UCity = citiesA.Union(citiesB);
// var CCity = citiesA.Intersect(citiesB);
// var OCity = citiesA.Except(citiesB);

// System.Console.WriteLine($"Unique: {string.Join(", ", UCity)}\n" + $"Common: {string.Join(", ", CCity)}\n" +$"Only in A: {string.Join(", ", OCity)}");


//task8
// var emails = new List<string> { "a@mail.com", "b@mail.com", "a@mail.com", "c@mail.com", "b@mail.com" };
// var duplicates = emails
// .GroupBy(e => e)
//   .Where(g => g.Count() > 1)
//  .Select(g => g.Key);

// System.Console.WriteLine("Duplicates: " + string.Join(", ", duplicates));

//task9
// int[] numbers = {1,2,3,4,5,6,7,8,9};

// var r1 = from n in numbers
//          where n % 2 == 0
//          orderby n descending
//          select n * 10;

// System.Console.WriteLine("Query syntax: " + string.Join(", ", r1));

//task10
// var orders = new List<Order>
// {
//     new Order{ Id=1, Amount=100m, IsPaid=true },
//     new Order{ Id=2, Amount=50m, IsPaid=false },
//     new Order{ Id=3, Amount=200m, IsPaid=true }
// };

// var e = orders.Where(o => o.IsPaid).Sum(o => o.Amount);
// var u = orders.Count(o => o.IsPaid == false);
// var h = orders.Where(o => o.IsPaid).Max(o => o.Amount);

// System.Console.WriteLine($"Total revenue: {e}");
// System.Console.WriteLine($"Unpaid orders: {u}");
// System.Console.WriteLine($"Highest paid order: {h}");

//task11
// var products = new List<string> { "Apple", "Banana", "Grusha", "Cacos" };
// string s = "ap";

// var sResult = products
// .Where(p => p.ToLower().Contains(s.ToLower()))
//     .OrderBy(p => p);

// System.Console.WriteLine("Results: " + string.Join(", ", sResult));

//task12
// IQueryable xatarli ast, chon agar filter yoki shart nadorust navisi, tamomi data az baza kashida meshavad va system sust meshavad.
// Srazu methods: Count(), ToList(), First(), FirstOrDefault(), Max(), Min(), Sum(), Average()

// Lenivo methods: Where(), Select(), OrderBy(), Take(), Skip()

//task13
// var result = students .Where(s => s.GPA > 3) .Select(s => s.FullName) .Count();
//Kod kor mekunad neki i luchshiy variant nest.

