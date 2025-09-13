using Session_01.Contexts;

namespace Session_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //CompanyG01DbContext dbContext = new CompanyG01DbContext();
            //try
            //{
            //    // Some Code
            //}
            //finally
            //{
            //    dbContext.Dispose();
            //}

            //using (CompanyG01DbContext dbContext = new CompanyG01DbContext())
            //{
            //    // Some Code
            //}

            using CompanyG01DbContext dbContext = new CompanyG01DbContext();
            //dbContext.Emploees;
            //dbContext.Database.EnsureCreated();
            //dbContext.Database.EnsureDeleted();

        }
    }
}
