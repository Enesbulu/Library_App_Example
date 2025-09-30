namespace Services.Concrats
{
    public interface IServiceManager
    {
        IBookService BookService { get; }
        IAuthorService AuthorService { get; }
        IMemberService MemberService { get; }
    }
}
