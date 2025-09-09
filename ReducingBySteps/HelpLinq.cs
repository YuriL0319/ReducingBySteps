using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReducingBySteps
{
    internal class HelpLinq
    {
        /*
            Список используемых методов расширения LINQ
            Select: определяет проекцию выбранных значений
            Where: определяет фильтр выборки
            OrderBy: упорядочивает элементы по возрастанию
            OrderByDescending: упорядочивает элементы по убыванию
            ThenBy: задает дополнительные критерии для упорядочивания элементов возрастанию
            ThenByDescending: задает дополнительные критерии для упорядочивания элементов по убыванию
            Join: соединяет две коллекции по определенному признаку
            Aggregate: применяет к элементам последовательности агрегатную функцию, которая сводит их к одному объекту
            GroupBy: группирует элементы по ключу
            ToLookup: группирует элементы по ключу, при этом все элементы добавляются в словарь
            GroupJoin: выполняет одновременно соединение коллекций и группировку элементов по ключу
            Reverse: располагает элементы в обратном порядке
            All: определяет, все ли элементы коллекции удовлятворяют определенному условию
            Any: определяет, удовлетворяет хотя бы один элемент коллекции определенному условию
            Contains: определяет, содержит ли коллекция определенный элемент
            Distinct: удаляет дублирующиеся элементы из коллекции
            Except: возвращает разность двух коллекцию, то есть те элементы, которые создаются только в одной коллекции
            Union: объединяет две однородные коллекции
            Intersect: возвращает пересечение двух коллекций, то есть те элементы, которые встречаются в обоих коллекциях
            Count: подсчитывает количество элементов коллекции, которые удовлетворяют определенному условию
            Sum: подсчитывает сумму числовых значений в коллекции
            Average: подсчитывает cреднее значение числовых значений в коллекции
            Min: находит минимальное значение
            Max: находит максимальное значение
            Take: выбирает определенное количество элементов
            Skip: пропускает определенное количество элементов
            TakeWhile: возвращает цепочку элементов последовательности, до тех пор, пока условие истинно
            SkipWhile: пропускает элементы в последовательности, пока они удовлетворяют заданному условию, и затем возвращает оставшиеся элементы
            Concat: объединяет две коллекции
            Zip: объединяет две коллекции в соответствии с определенным условием
            First: выбирает первый элемент коллекции
            FirstOrDefault: выбирает первый элемент коллекции или возвращает значение по умолчанию
            Single: выбирает единственный элемент коллекции, если коллекция содержит больше или меньше одного элемента, то генерируется исключение
            SingleOrDefault: выбирает единственный элемент коллекции. Если коллекция пуста, возвращает значение по умолчанию. Если в коллекции больше одного элемента, генерирует исключение
            ElementAt: выбирает элемент последовательности по определенному индексу
            ElementAtOrDefault: выбирает элемент коллекции по определенному индексу или возвращает значение по умолчанию, если индекс вне допустимого диапазона
            Last: выбирает последний элемент коллекции
            LastOrDefault: выбирает последний элемент коллекции или возвращает значение по умолчанию


            Select
            var names = from p in people select p.Name;
            var names = people.Select(u => u.Name);
            
            var personnel = from p in people
               let name = $"Mr. {p.Name}"
               let year = DateTime.Now.Year - p.Age
               select new
            {
                Name = name,
                Year = year
            };
            
            Выборка из нескольких источников
            var enrollments = from course in courses    //  выбираем по одному курсу
             from student in students       //  выбираем по одному студенту
             select new { Student = student.Name, Course = course.Title};   // соединяем каждого студента с каждым курсом

            SelectMany и сведение объектов
            var employees = companies.SelectMany(c => c.Staff);
            var employees = from c in companies
                from emp in c.Staff
                select emp;

            var companies = new List<Company>
            {
                new Company("Microsoft", new List<Person> {new Person("Tom"), new Person("Bob")}),
                new Company("Google", new List<Person> {new Person("Sam"), new Person("Mike")}),
            };
 
            var employees = companies.SelectMany(c => c.Staff,
                                                (c, emp)=> new { Name = emp.Name, Company = c.Name });
            
            var employees = from c in companies
                            from emp in c.Staff
                            select new { Name = emp.Name, Company = c.Name };

            Where
            var selectedPeople = from p in people
                     where p.Age > 25
                     select p;
            var selectedPeople = people.Where(p=> p.Age > 25);
            Сложные фильтры
            var selectedPeople = from person in people
                    from lang in person.Languages
                    where person.Age < 28
                    where lang == "english"
                    select person;    
            var selectedPeople = people.SelectMany(u => u.Languages,
                            (u, l) => new { Person = u, Lang = l })
                          .Where(u => u.Lang == "english" && u.Person.Age < 28)
                          .Select(u=>u.Person);


            Множественные критерии сортировки
            // с помощью оператора orderby
            var sortedPeople1 = from p in people
                  orderby p.Name, p.Age descending  // сортировка по возрасту по убыванию
                  select p;
            var sortedPeople2 = people.OrderBy(p => p.Name).ThenByDescending(p=>p.Age);

            Разность последовательностей
            // разность последовательностей
            var result = soft.Except(hard);
            В данном случае из массива soft убираются все элементы, которые есть в массиве hard.
            //Пересечение последовательностей
            // пересечение последовательностей
            var result = soft.Intersect(hard);
            Так как оба набора имеют только один общий элемент, то соответственно только он и попадет в результирующую выборку:

            Удаление дубликатов
            // удаление дублей
            var result = soft.Distinct();

            Объединение последовательностей
            string[] soft = { "Microsoft", "Google", "Apple"};
            string[] hard = { "Apple", "IBM", "Samsung"};
 
            // объединение последовательностей
            var result = soft.Union(hard);

            Если же нам нужно простое объединение двух наборов, то мы можем использовать метод Concat:
            var result = soft.Concat(hard);


            Метод Aggregate
            int[] numbers = { 1, 2, 3, 4, 5};
 
            int query = numbers.Aggregate((x,y)=> x - y);
            Console.WriteLine(query);   // -13

            string[] words = { "Gaudeamus", "igitur", "Juvenes", "dum", "sumus" };
            var sentence = words.Aggregate("Text:", (first, next) => $"{first} {next}");


            TakeWhile
            Метод TakeWhile() выбирает цепочку элементов, начиная с первого элемента, пока они удовлетворяют определенному условию:

            TakeWhile(Func<TSource, bool> predicate);
            В метод передается делегат, который представляет условие, он получает каждый элемент коллекции и возвращает значение true, если элемент соответствует условию. Например:

            string[] people = { "Tom", "Sam", "Mike", "Kate", "Bob" };
            // извлекаем первые элементы, длина которых равна 3
            var result = people.TakeWhile(p=> p.Length == 3);    // "Tom", "Sam"
 
            foreach (var person in result)
                Console.WriteLine(person);
            Здесь метод TakeWhile выбирает элементы, длина которых равна 3 символам. Первые два элемента массива people ("Tom", "Sam") соответствуют этому условию и поэтому будут выбраны в выходную коллекцию. На третьем элементе ("Mike") цепочка обрывается, поэтому последний элемент ("Bob"), длина которго тоже равна 3-м символам, не будет включен в выходную коллекцию:


            Оператор group by
            Person[] people =
            {
                new Person("Tom", "Microsoft"), new Person("Sam", "Google"),
                new Person("Bob", "JetBrains"), new Person("Mike", "Microsoft"),
                new Person("Kate", "JetBrains"), new Person("Alice", "Microsoft"),
            };
 
            var companies = from person in people
                            group person by person.Company;
 
            foreach(var company in companies)
            {
                Console.WriteLine(company.Key);
 
                foreach(var person in company)
                {
                    Console.WriteLine(person.Name);
                }
                Console.WriteLine(); // для разделения между группами
            }
            record class Person(string Name, string Company);
            
            
            Перепишем предыдущий пример с помощью метода GroupBy:
            Person[] people =
            {
                new Person("Tom", "Microsoft"), new Person("Sam", "Google"),
                new Person("Bob", "JetBrains"), new Person("Mike", "Microsoft"),
                new Person("Kate", "JetBrains"), new Person("Alice", "Microsoft"),
            };
 
            var companies = people.GroupBy(p => p.Company);
 
            foreach(var company in companies)
            {
                Console.WriteLine(company.Key);
 
                foreach(var person in company)
                {
                    Console.WriteLine(person.Name);
                }
                Console.WriteLine(); // для разделения между группами
            }
 
            record class Person(string Name, string Company);


            Создание нового объекта при группировке
            Person[] people =
            {
                new Person("Tom", "Microsoft"), new Person("Sam", "Google"),
                new Person("Bob", "JetBrains"), new Person("Mike", "Microsoft"),
                new Person("Kate", "JetBrains"), new Person("Alice", "Microsoft"),
            };
 
            var companies = from person in people
                            group person by person.Company into g
                            select new { Name = g.Key, Count = g.Count() }; ;
 
            foreach(var company in companies)
            {
                Console.WriteLine($"{company.Name} : {company.Count}");
            }
 
            record class Person(string Name, string Company);

            Аналогичная операция с помощью метода GroupBy():

            var companies = people
                                .GroupBy(p=>p.Company)
                                .Select(g => new { Name = g.Key, Count = g.Count() });



            Метод Zip
            Метод Zip() последовательно объединяет соответствующие элементы текущей последовательности со второй последовательностью, которая передается в метод в качестве параметра. То есть первый элемент из первой последовательности объединяется с первым элементом из второй последовательности, второй элемент из первой последовательности соединяется со вторым элементом из второй последовательности и так далее. Результатом метода является коллекция кортежей, где каждый кортеж хранит пару соответствующих элементов из обоих последовательностей:

            var courses = new List<Course> { new Course("C#"), new Course("Java") };
            var students = new List<Student> { new Student("Tom"), new Student("Bob") };
 
            var enrollments = courses.Zip(students);
 
            foreach (var enrollment in enrollments)
                Console.WriteLine($"{enrollment.First} - {enrollment.Second}");
 
            record class Course(string Title);  // учебный курс
            record class Student(string Name);  // студент
            Здесь метод Zip объединяет соответствующие элементы из списков courses и students. В результате создается новая коллекция, которая хранит набор кортежей. Каждый кортеж в ней имеет два элемента. Первый элемент из свойства First представляет объект текущей коллекции (в данном случае объект Course), а второй элемент (в свойстве Second) хранит объект второй последовательности (в данном случае объект Student).













        */
    }
}
