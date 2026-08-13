using FluentAssertions;
using HackerRank1.Api;
using HackerRank1.Api.Features.Books;
using HackerRank1.Api.Features.Libraries;
using HackerRank1.Api.Features.Users;
using HackerRank1.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace LibraryService.Tests
{
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> factory;
        private readonly LibraryContext context;

        public HttpClient Client { get; private set; }

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            this.factory = factory;
            context = new LibraryContext(new DbContextOptionsBuilder<LibraryContext>()
                .UseSqlite("DataSource=:memory:")
                .EnableSensitiveDataLogging()
                .Options);

            Client = this.factory.WithWebHostBuilder(builder =>
                builder.ConfigureLogging(logging =>
                    {
                        logging.ClearProviders();
                    })
                    .ConfigureServices(services =>
                    {
                        services.RemoveAll(typeof(LibraryContext));
                        services.RemoveAll(typeof(DbContextOptions<LibraryContext>));
                        services.AddSingleton(context);

                        context.Database.OpenConnection();
                        context.Database.EnsureCreated();
                        context.SaveChanges();

                        foreach (var entity in context.ChangeTracker.Entries().ToList())
                        {
                            entity.State = EntityState.Detached;
                        }
                    })
            ).CreateClient();
        }

        private async Task AuthenticateAsync(string email = "user@test.com")
        {
            var registerResponse = await Client.PostAsync(
                "/api/users/register",
                new StringContent(JsonConvert.SerializeObject(new RegisterRequest
                {
                    Email = email,
                    Password = "Test1234!"
                }), Encoding.UTF8, "application/json"));

            registerResponse.StatusCode.Should().BeEquivalentTo(StatusCodes.Status201Created);

            var loginResponse = await Client.PostAsync(
                "/api/users/login",
                new StringContent(JsonConvert.SerializeObject(new LoginRequest
                {
                    Email = email,
                    Password = "Test1234!"
                }), Encoding.UTF8, "application/json"));

            loginResponse.StatusCode.Should().BeEquivalentTo(StatusCodes.Status200OK);
            var token = JsonConvert.DeserializeObject<TokenResponse>(loginResponse.Content.ReadAsStringAsync().Result);

            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.token);
        }

        private async Task SeedLibrary()
        {
            var libraries = new List<Library>
            {
                new Library { Name = "Library Name 1", Location = "Location 1" },
                new Library { Name = "Library Name 2", Location = "Location 2" },
                new Library { Name = "Library Name 3", Location = "Location 3" },
                new Library { Name = "Library Name 4", Location = "Location 4" }
            };

            await context.Libraries.AddRangeAsync(libraries);
            await context.SaveChangesAsync();
        }

        private async Task SeedBook(string bookName, int libraryId)
        {
            var bookForm = new CreateBookRequest
            {
                Name = bookName
            };

            await Client.PostAsync(
                $"/api/libraries/{libraryId}/books",
                new StringContent(JsonConvert.SerializeObject(bookForm), Encoding.UTF8, "application/json"));
        }

        [Fact]
        public async Task TestAddBook_Ok_GetBook_NotFound()
        {
            await AuthenticateAsync();
            await SeedLibrary();

            var bookForm = new CreateBookRequest
            {
                Name = "Test book 1",
            };

            var response1 = await Client.PostAsync(
                "/api/libraries/1/books",
                new StringContent(JsonConvert.SerializeObject(bookForm), Encoding.UTF8, "application/json"));

            response1.StatusCode.Should().BeEquivalentTo(StatusCodes.Status201Created);

            bookForm = new CreateBookRequest
            {
                Name = "Test book 2",
            };

            var response2 = await Client.PostAsync(
                "/api/libraries/100/books",
                new StringContent(JsonConvert.SerializeObject(bookForm), Encoding.UTF8, "application/json"));

            response2.StatusCode.Should().BeEquivalentTo(StatusCodes.Status404NotFound);
        }

        [Fact]
        public async Task TestGetBooks_Ok_NotFound()
        {
            await AuthenticateAsync();
            await SeedLibrary();

            await SeedBook("test book 1", 1);
            await SeedBook("test book 2", 1);

            var response1 = await Client.GetAsync("/api/libraries/2/books");
            response1.StatusCode.Should().BeEquivalentTo(StatusCodes.Status200OK);
            var books = JsonConvert.DeserializeObject<IEnumerable<BookDto>>(response1.Content.ReadAsStringAsync().Result).ToList();
            books.Count.Should().Be(0);

            var response2 = await Client.GetAsync("/api/libraries/1/books");
            response2.StatusCode.Should().BeEquivalentTo(StatusCodes.Status200OK);
            var books2 = JsonConvert.DeserializeObject<IEnumerable<BookDto>>(response2.Content.ReadAsStringAsync().Result).ToList();
            books2.Count.Should().Be(2);

            var response3 = await Client.GetAsync("/api/libraries/31232/books");
            response3.StatusCode.Should().BeEquivalentTo(StatusCodes.Status404NotFound);
        }

        [Fact]
        public async Task TestDeleteLibrary()
        {
            await AuthenticateAsync();
            await SeedLibrary();

            var bookForm = new CreateBookRequest
            {
                Name = "test book 1",
            };

            var response0 = await Client.PostAsync(
                "/api/libraries/1/books",
                new StringContent(JsonConvert.SerializeObject(bookForm), Encoding.UTF8, "application/json"));
            response0.StatusCode.Should().BeEquivalentTo(StatusCodes.Status201Created);

            var response1 = await Client.DeleteAsync("/api/libraries/1");
            response1.StatusCode.Should().BeEquivalentTo(StatusCodes.Status204NoContent);

            var response2 = await Client.GetAsync("/api/libraries/1/books");
            response2.StatusCode.Should().BeEquivalentTo(StatusCodes.Status404NotFound);

            var response3 = await Client.DeleteAsync("/api/libraries/1");
            response3.StatusCode.Should().BeEquivalentTo(StatusCodes.Status404NotFound);
        }

        [Fact]
        public async Task TestRegisterDuplicateEmail_ReturnsConflict()
        {
            var registerRequest = new RegisterRequest
            {
                Email = "duplicate@test.com",
                Password = "Test1234!"
            };

            var response1 = await Client.PostAsync(
                "/api/users/register",
                new StringContent(JsonConvert.SerializeObject(registerRequest), Encoding.UTF8, "application/json"));

            response1.StatusCode.Should().BeEquivalentTo(StatusCodes.Status201Created);

            var response2 = await Client.PostAsync(
                "/api/users/register",
                new StringContent(JsonConvert.SerializeObject(registerRequest), Encoding.UTF8, "application/json"));

            response2.StatusCode.Should().BeEquivalentTo(StatusCodes.Status409Conflict);
        }

        [Fact]
        public async Task TestLoginWrongPassword_ReturnsUnauthorized()
        {
            var registerResponse = await Client.PostAsync(
                "/api/users/register",
                new StringContent(JsonConvert.SerializeObject(new RegisterRequest
                {
                    Email = "wrongpass@test.com",
                    Password = "Test1234!"
                }), Encoding.UTF8, "application/json"));

            registerResponse.StatusCode.Should().BeEquivalentTo(StatusCodes.Status201Created);

            var loginResponse = await Client.PostAsync(
                "/api/users/login",
                new StringContent(JsonConvert.SerializeObject(new LoginRequest
                {
                    Email = "wrongpass@test.com",
                    Password = "WrongPassword!"
                }), Encoding.UTF8, "application/json"));

            loginResponse.StatusCode.Should().BeEquivalentTo(StatusCodes.Status401Unauthorized);
        }

        [Fact]
        public async Task TestCatalogWithoutToken_ReturnsUnauthorized()
        {
            var response = await Client.GetAsync("/api/libraries");
            response.StatusCode.Should().BeEquivalentTo(StatusCodes.Status401Unauthorized);
        }
    }
}
