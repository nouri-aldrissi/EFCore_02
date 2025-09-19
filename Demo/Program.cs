using Demo.Contexts;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //MyCompanyG02DbContext dbContext = new MyCompanyG02DbContext();
            //try 
            //{
            //    //Some Code
            //}
            //finally
            //{ 
            //    dbContext.Dispose(); // Close Connection
            //}

            //using (dbContext) // Dispose will be called automatically
            //{
            //    //Some Code
            //}
            using MyCompanyG02DbContext dbContext = new MyCompanyG02DbContext(); //
            #region Add
            //Employee employee = new Employee()
            //{
            //    EmpName = "Ahmed Omar",
            //    Email = "Ahmed@gmail.com",
            //    Salary = 5000,
            //    Age = 25,
            //    PhoneNumber = "01111111111",
            //    Password = "0000"
            //};
            //  Console.WriteLine(dbContext.Entry<Employee>(employee).State);

            //   dbContext.Employees.Add(employee);
            //   dbContext.Add(employee);

            //Console.WriteLine(dbContext.Entry<Employee>(employee).State);

            //dbContext.SaveChanges();

            //Console.WriteLine(dbContext.Entry<Employee>(employee).State);
            #endregion

            #region Select
            //var Emp = dbContext.Employees.Where(E => E.Id == 1).FirstOrDefault();
            //var Emp = dbContext.Employees.FirstOrDefault(E => E.Id == 1);
            //if (Emp != null)
            //{
            //    Console.WriteLine($"ID: {Emp.Id}, Name: {Emp.EmpName}, Salary: {Emp.Salary}, Age: {Emp.Age}, Email: {Emp.Email}, Phone: {Emp.PhoneNumber}");
            //    Console.WriteLine(dbContext.Entry<Employee>(employee).State);
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}


            #endregion

            #region Update
            //var Emp = dbContext.Employees.FirstOrDefault(E => E.Id == 1);
            //if (Emp != null)
            //{
            //    Emp.EmpName = "Ali Ahmed";
            //    Emp.Salary = 7000;
            //    Console.WriteLine(dbContext.Entry<Employee>(Emp).State); // Modified
            //    dbContext.SaveChanges();
            //    Console.WriteLine(dbContext.Entry<Employee>(Emp).State); // Unchanged
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}


            #endregion

            #region Remove
            //var Emp = dbContext.Employees.FirstOrDefault(E => E.Id == 1);
            //if (Emp != null)
            //{
            //    dbContext.Employees.Remove(Emp);
            //    Console.WriteLine(dbContext.Entry<Employee>(Emp).State); 
            //    dbContext.SaveChanges();
            //    Console.WriteLine(dbContext.Entry<Employee>(Emp).State); 
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}

            #endregion
        }
    }
}
