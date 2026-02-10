using Library.Host.Contracts.Books;
using Library.Host.Contracts.Borrowing;
using Library.Host.Contracts.Members;
using Library.Models;
using Mapster;

namespace Library.Host.Mapping
{
    public static class MapsterConfig
    {
        public static TypeAdapterConfig Register()
        {
            var config = new TypeAdapterConfig();

            config.NewConfig<Book, BookResponse>();
            config.NewConfig<CreateBookRequest, Book>();
            config.NewConfig<UpdateBookRequest, Book>();

            config.NewConfig<Member, MemberResponse>();
            config.NewConfig<CreateMemberRequest, Member>();

            config.NewConfig<Library.BL.Services.BorrowingResult, BorrowingResultResponse>();

            return config;
        }
    }
}
