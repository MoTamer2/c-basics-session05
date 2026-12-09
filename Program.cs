namespace c_basics_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1 
            // Q1 :Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
            var Book = new Book();
            Console.WriteLine(Book.password);

            // ITS PRIVATE so we cant access
            #endregion
        }
    }
}
