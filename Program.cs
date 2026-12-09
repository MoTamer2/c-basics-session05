namespace c_basics_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1 
            // Q1 :Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
            // var Book = new Book();
            // Console.WriteLine(Book.password);
            // ITS PRIVATE so we cant access
            #endregion

            #region Question2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why ?
            //var Book = new Book();
            //Console.WriteLine(Book.copiesInStock);
            // it will combile 3lshan internal momken n3mlha access mn ay 7ta 
            #endregion

            #region Question 3
            //Add a public string Title; field to Book. Set it and print it from Main.
            //var Book = new Book();
            //Book.Title = "msa msa";
            //Console.WriteLine(Book.Title);
            #endregion
        }
    }
}
