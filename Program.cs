// using System.Runtime.CompilerServices;

// var spisok=new List<string>();
// spisok.Add("appale");
// spisok.Add("orange");
// spisok.Add("banana");

// // System.Console.WriteLine(spisok.Count);
// // spisok.Remove("banana");
// // var a=spisok.Contains("appale");
// // System.Console.WriteLine(a);
// // var spisok2=new List<string>();
// // spisok2.AddRange(spisok);
// foreach (var item in spisok)
// {
//     System.Console.WriteLine(item);
// }
// // spisok2.Clear();
// spisok.Insert(0, "grape");
// // spisok.RemoveAt(1);
// // foreach (var item in spisok)
// // {    Console.WriteLine(item);
// //     if (item.Count() == 0)
// //     {
// //         System.Console.WriteLine("xoli");
// //         break;
// //     }
// //     else
// //     {
// //         System.Console.WriteLine("purr");
// //         break;
// //     }
// // }


//homework--------------------------------------------------------------------------

//task1----------------------------------------------------------------------------
// var numbers=new List<int>{1,2,3,4,5};
// int sum=0;
// foreach (var item in numbers)
// {
//     sum+=item;
// }
// System.Console.WriteLine(sum);
//task2+-------------------------------------------------------------------
// List<string> words = new List<string>{ "hello", "world", "!" };
// string concat=" ";
// foreach (var item in words)
// {
//     concat+=item+" ";
// }
// System.Console.WriteLine(concat+" ");
//taks3------------------------------------------------------------------------
// List<DateTime> dates = new List<DateTime>
// {
// new DateTime(2020, 10, 1),
// new DateTime(2022, 8, 15),
// new DateTime(2021, 4, 28)
// };
// Console.WriteLine("The sorted dates are:");
// dates.Sort();
// foreach(DateTime date in dates)
// {
//  Console.WriteLine(date.ToShortDateString());
// }
//task4---------------------------------------------------------------------------------
// using System.ComponentModel.Design;
// List<double> numbers = new List<double>{ 3.5, 2.7, 6.9, 1.2 };
// double sum=0;
// foreach (var item in numbers)
// {
//     sum+=item;
// }
// double a=sum/numbers.Count();
// Console.WriteLine($"The average value of all the elements in the list is: {a}" );
//task5---------------------------------------------------------------------------------
// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// Console.WriteLine("The filtered numbers are:");
// List<int> number=numbers.FindAll(x=>x%2==0);
// foreach(var ite in number)
// {
   
//         Console.Write(ite+" ");
    
// }
//task6----------------------------------------------------------------------------
// List<bool> values = new List<bool>{ true, true, false };
// bool a=values.All(v=>v==true);
// Console.WriteLine("Are all the values in the list true? " + a);
//task7-8-9-10-----------------------------------------------------------------------------
// List<int> ints=new List<int>{1,3,5,6,8};
// // ints.RemoveAt(3);
// // bool a=ints.Contains(3);
// // System.Console.WriteLine(a);
// // ints.Add(4);
// foreach (var item in ints)
// {
//     System.Console.WriteLine(item);
// }