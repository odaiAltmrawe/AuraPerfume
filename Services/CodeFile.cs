//using ConsoleApp3.Data;
//using ConsoleApp3.Models;

//var context = new ApplicationContext();

//var stocks = context.Blogs.ToList(); // to selecet all data
//// if you have a massive number of rows , then all rows from the database
////this will be a bad practise to do , because this will harm ther performance 

//// to select one element : 
//var element = context.Blogs.Find(100); // 100 : the primary key

////if the table has an colounm and its data were uniqe , then you can use this :
//var element1 = context.Blogs.Single();// give it a lambda function like m=> m.name == "odai"
//// you can use or default
//var element2 = context.Blogs.SingleOrDefault();
////first function : returns the first entry that satisfis the lambda function
//var element3 = context.Blogs.First();// give it a lambda function like m=> m.name == "odai"
//// last funtion : the opeset of the first function but you have to use Orderby 
//var element4 = context.Blogs.OrderBy(m => m.Id).Last();// give it a lambda function like m=> m.name == "odai"
//// if no data in the table all of those will return the same error : Sequnce contains no data

////use Where to select a group of data from the table : 
//var elements = context.Blogs.Where(m => m.Id > 50).ToList();
//// the where will be executed on the data server side 


////if you wanna just know if there are data with or without any attributet with a spasifide vlaue 
//// you can use Any(), it returns true or false : 
//var el = context.Blogs.Any();// give it a lambda function like m=> m.name == "odai"
//// All : give it a lambda function like m=> m.name == "odai", and if one row has data anot = to "odai" will return false
//var el1 = context.Blogs.All(m => m.URL == "odai");
///////////////////////////////////
////Avarge , Count , Sum , use .Where(m=>m.Id >50) with it to apply on group of data
////Max , Min, the same thing

//// sorting : (there os OrderByDescending function ) use ThenBy or ThenByDescending to sort the output using another colounm
//var el3 = context.Blogs.OrderBy(m => m.Id).ToList();
//// selection : allows us to slelect what is the colounms that I wanna get it from the database
////and I can change the shape of the object using the ananomuse object in C#, or any Class you want (Projection).
//var elementss = context.Blogs.Select(m => new { eleId = m.Id, eleURL = m.URL }).ToList();
////Distinct: select but uniqe rowssssss, if there is any colunm differ ,then use Select before it to ahnge the object shape , then use it.
/////////////////////////////////////////////
/////for pagenation : .Take vs .Skip 
//var el4 = context.Blogs.Skip(10).Take(10); // skip the first 10, and take the 10 after that 10.
//                                           //var el4 = context.Blogs.Skip((pagenumber - 1) * pagesize).Take(pagesize);

//// GroupBy --

////////////////////////////
/////the Inner Join Usin .Join (Extension Method)
/////
//// if do you wnna just send the data to the frontend , so all what to do is use AsNoTracking()
//// this thing will give better performance