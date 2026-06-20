using ContactsService.Application.Localization;
using ContactsService.Domain.Abstractions;
using FluentAssertions;

namespace ContactsService.Tests.Application;

public class FaExceptionMessageTests
{
    [Fact]
    public void Resolve_maps_a_known_code_to_farsi()
    {
        FaExceptionMessage.Resolve(new Error("PhoneNumber.Invalid"))
            .Should().Be("شماره تلفن نامعتبر است.");
    }

    [Fact]
    public void Resolve_falls_back_to_the_error_message_for_unknown_codes()
    {
        FaExceptionMessage.Resolve(new Error("Validation", "نام الزامی است."))
            .Should().Be("نام الزامی است.");
    }
}
