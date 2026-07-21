using System.Globalization;

namespace Advanced01;

class Program
{
    static void Main(string[] args)
    {
        #region Q1

        Console.WriteLine("\t\tQUESTION 1");

        Console.WriteLine(
            "- It designed to be suitable to use any type(it uses type parameters that are replaced with actual types when you create an instance)");
        Console.WriteLine("- To avoid the code duplication and increase the performance(no boxing or unboxing)");

        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q2

        Console.WriteLine("\t\tQUESTION 2");

        string st2 = """
                   class Container<T> 
                   {
                        List<T> items = new List<T>();
                        
                        public void Add(T item) => items.Add(item);
                        
                        public T Get(int index) => items[index];
                   } 
                   """;
        Console.WriteLine(st2);

        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q3

        Console.WriteLine("\t\tQUESTION 3");

        Console.WriteLine("- It let a generic type or method work with more than one independent type placeholder at once");
        string st3 = """
                     - class Pair<TKey, TValue>
                     {
                        TKey Key { get; set; }
                        TValue Value { get; set; }
                        
                        public Pair(TKey key, TValue value)
                        {
                            Key = key;
                            Value = value;
                        }
                     }
                     """;
        Console.WriteLine(st3);
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q4

        Console.WriteLine("\t\tQUESTION 4");

        Console.WriteLine("- It declares its own type parameters, it can exist in both generic and non-generic classes, the compiler often infers the type argument");
        string st4 = """
                     - public static void Swap<T>(ref T a, ref T b)
                     {
                         T temp = a;
                         a = b;
                         b = temp;
                     }
                     """;
        Console.WriteLine(st4);
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q5

        Console.WriteLine("\t\tQUESTION");

        string st5 = """
                     public T Max<T>(T a, T b)
                     {
                        return (a > b) ? a : b;
                     }
                     """;
        Console.WriteLine(st5);
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q6

        Console.WriteLine("\t\tQUESTION 6");

        Console.WriteLine("- It define contracts with type parameters");
        string st6 = """
                     - interface IRepository<T> where T : class
                     {
                        T? GetById(int id);
                        IEnumerable<T> GetAll();
                        void Add(T entity);
                        void Update(T entity);
                        void Delete(int id);
                     }
                     """;
        Console.WriteLine(st6);
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q7

        Console.WriteLine("\t\tQUESTION 7");

        Console.WriteLine("- It restricts T to be value types only");
        string st7 = """
                     - public struct Nullable<T> where T : struct
                     {
                         private readonly bool _hasValue;
                         private readonly T _value;

                         public bool HasValue => _hasValue;
                         public T Value => _hasValue ? _value 
                             : throw new InvalidOperationException();

                         public Nullable(T value)
                         {
                             _hasValue = true;
                             _value = value;
                         }
                     }
                     """;
        Console.WriteLine(st7);
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q8

        Console.WriteLine("\t\tQUESTION 8");

        Console.WriteLine("- It restricts T to be reference types only");
        string st8 = """
                     - public class Cache<T> where T : class
                     {
                         private T? _cachedItem;

                         public T? Get() => _cachedItem;

                         public void Set(T item)
                         {
                             _cachedItem = item;
                         }

                         public void Clear()
                         {
                             _cachedItem = null;
                         }

                         public bool IsSame(T other)
                         {
                             return ReferenceEquals(_cachedItem, other);
                         }
                     }
                     """;
        Console.WriteLine(st8);
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q9

        Console.WriteLine("\t\tQUESTION 9");

        Console.WriteLine("- It requires T to have a public parameterless constructor");
        string st9 = """
                     - public class Factory<T> where T : new()
                     {
                         public T Create()
                         {
                             return new T();
                         }

                         public List<T> CreateMany(int count)
                         {
                             var list = new List<T>();
                             for (int i = 0; i < count; i++)
                             {
                                 list.Add(new T());
                             }
                             return list;
                         }
                     }
                     """;
        Console.WriteLine(st9);
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q10

        Console.WriteLine("\t\tQUESTION 10");

        Console.WriteLine("- It requires T to implement a specific interface");
        string st10 = """
                      - public class Sorter<T> where T : IComparable<T>
                      {
                          public void BubbleSort(T[] array)
                          {
                              for (int i = 0; i < array.Length - 1; i++)
                              {
                                  for (int j = 0; j < array.Length - i - 1; j++)
                                  {
                                      if (array[j].CompareTo(array[j + 1]) > 0)
                                      {
                                          (array[j], array[j + 1]) = (array[j + 1], array[j]);
                                      }
                                  }
                              }
                          }

                          public T FindMax(T[] array)
                          {
                              T max = array[0];
                              foreach (var item in array)
                              {
                                  if (item.CompareTo(max) > 0) max = item;
                              }
                              return max;
                          }
                      }
                      """;
        Console.WriteLine(st10);
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q11

        Console.WriteLine("\t\tQUESTION 11");

        Console.WriteLine("- It  restricts a generic type parameter to only accept that class or types derived from it");
        string st11 = """
                      class AnimalShelter<T> where T : Animal
                      {
                          public void Feed(T animal)
                          {
                              animal.Eat();
                          }
                      }
                      """;
        Console.WriteLine(st11);
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q12

        Console.WriteLine("\t\tQUESTION 12");

        Console.WriteLine("- single type parameter with multiple constraints");
        string st12_1 = """
                        public class EntityManager<T> 
                            where T : class, IEntity, new()
                        {
                            public T CreateAndSave()
                            {
                                var entity = new T();      
                                entity.Id = Guid.NewGuid();
                                return entity;
                            }
                        }
                        """;
        Console.WriteLine(st12_1);
        Console.WriteLine("- multiple type parameters with different constraints");
        string st12_2 = """
                        public class Mapper<TSource, TDest>
                            where TSource : class
                            where TDest : class, new()
                        {
                            public TDest Map(TSource source)
                            {
                                var dest = new TDest();
                                return dest;
                            }
                        }
                        """;
        Console.WriteLine(st12_2);
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q13

        Console.WriteLine("\t\tQUESTION 13");

        Console.WriteLine("It returns the default value for type T");
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q14

        Console.WriteLine("\t\tQUESTION 14");

        string st14 = """
                      public class SafeList<T>
                      {
                            List<T> items = new List<T>();
                            
                            public void Add(T item) => items.Add(item);
                            
                            public T Get(int index)
                            {
                                if (index < 0 || index >= items.Count)
                                    return default(T);

                                return items[index];
                            }
                      }
                      """;
        Console.WriteLine(st14);
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q15

        Console.WriteLine("\t\tQUESTION 15");

        Console.WriteLine("- It allows you to use a more derived type than originally specified\n" +
                          "- out is modifier is used when you want a method to return data back to the caller through a parameter");
        
        Console.WriteLine(new string('-', 70));

        #endregion 
        
        #region Q16

        Console.WriteLine("\t\tQUESTION 16");

        Console.WriteLine("- It allows you to use a less derived type than originally specified\n" +
                          "- in is modifier passes an argument by reference, but guarantees that the method cannot modify its value");
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q17

        Console.WriteLine("\t\tQUESTION 17");

        Console.WriteLine("- Covariance from derived to base, output only, like IEnumerable and think as producer\n" +
                          "- Contravariance from base to derived, input only, like Action think as consumer");
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q18

        Console.WriteLine("\t\tQUESTION 18");

        Console.WriteLine("Each closed generic type has its own copy of static fields. List<int> and List<string> have separate static data");
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q19

        Console.WriteLine("\t\tQUESTION 19");

        Console.WriteLine("Generic classes can inherit from other generic or non-generic classes. Several patterns are possible\n" +
                          "1- inherit and pass type parameter\n" +
                          "2- inherit with concrete type\n" +
                          "3- add new type parameter");
        
        Console.WriteLine(new string('-', 70));

        #endregion

        #region Q20

        Console.WriteLine("\t\tQUESTION 20");
        string st20 = """
                      public class Cach<TKey, TValue>
                      {
                          public List<KeyValuePair<TKey, TValue>> items = new List<KeyValuePair<TKey, TValue>>();

                          public void Add(TKey key, TValue value)
                          {
                              items.Add(new KeyValuePair<TKey, TValue>(key, value));
                              Console.WriteLine($"key {key} with value {value} is added successfully");
                          }

                          public void Remove(TKey key)
                          {
                              items.RemoveAll(x => x.Key.Equals(key));
                              Console.WriteLine($"key {key} is removed successfully");
                          }

                          public List<KeyValuePair<TKey, TValue>> Get(TKey key)
                          {
                              return items.FindAll(x => x.Key.Equals(key));
                          }
                          
                          // i don't understand or make expiration support of this question
                      }
                      """;
        Console.WriteLine(st20);
        Console.WriteLine(new string('-', 70));
        
        #endregion
    }
}
