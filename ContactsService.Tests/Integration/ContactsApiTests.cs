using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ContactsService.Tests.Integration;

public class ContactsApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_is_ok()
    {
        var response = await _client.GetAsync("/api/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_then_find_by_tag()
    {
        var create = await _client.PostAsJsonAsync("/api/contacts",
            new { userId = 1, firstName = "علی", lastName = "یعقوبی", phone = "09123456789", tag = "team-alpha" });
        create.StatusCode.Should().Be(HttpStatusCode.Created);

        var byTag = await _client.GetAsync("/api/contacts/by-tag?tag=team-alpha&userId=1");

        (await byTag.Content.ReadAsStringAsync()).Should().Contain("یعقوبی");
    }

    [Fact]
    public async Task Invalid_create_returns_400_in_farsi()
    {
        var response = await _client.PostAsJsonAsync("/api/contacts",
            new { userId = 1, firstName = "", lastName = "", phone = "", tag = "" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadAsStringAsync()).Should().Contain("نام الزامی است.");
    }

    [Fact]
    public async Task Update_missing_returns_404_in_farsi()
    {
        var response = await _client.PutAsJsonAsync($"/api/contacts/{Guid.NewGuid()}",
            new { userId = 1, firstName = "علی", lastName = "یعقوبی", phone = "09123456789", tag = "x" });

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await response.Content.ReadAsStringAsync()).Should().Contain("مخاطب یافت نشد.");
    }

    [Fact]
    public async Task Search_finds_a_contact_by_name_substring()
    {
        await _client.PostAsJsonAsync("/api/contacts",
            new { userId = 1, firstName = "علی", lastName = "یعقوبی", phone = "09120000009", tag = "search" });

        var search = await _client.GetAsync("/api/contacts/search?term=" + Uri.EscapeDataString("یعقوب") + "&userId=1");

        (await search.Content.ReadAsStringAsync()).Should().Contain("یعقوبی");
    }
}
