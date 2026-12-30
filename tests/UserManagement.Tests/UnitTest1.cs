
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using UserManagement.Application.DTOs;

namespace UserManagement.Tests;

public class CreateUserDtoTests
{
    private static IList<ValidationResult> Validate(CreateUserDto dto)
    {
        var context = new ValidationContext(dto);
        var results = new List<ValidationResult>();

        Validator.TryValidateObject(
            dto,
            context,
            results,
            validateAllProperties: true
        );

        return results;
    }

    [Fact]
    public void ShouldBeValid_WhenAllFieldsAreCorrect()
    {
        var dto = new CreateUserDto
        {
            FirstName = "Juan",
            LastName = "Perez",
            Email = "juan@example.com",
            Password = "Password123",
            RoleId = 2
        };

        var results = Validate(dto);

        Assert.Empty(results);
    }

    [Fact]
    public void ShouldBeInvalid_WhenEmailHasIncorrectFormat()
    {
        var dto = new CreateUserDto
        {
            FirstName = "Juan",
            LastName = "Perez",
            Email = "correo-invalido",
            Password = "Password123",
            RoleId = 2
        };

        var results = Validate(dto);

        Assert.Contains(results, result =>
            result.MemberNames.Contains(nameof(CreateUserDto.Email)));
    }

    [Fact]
    public void ShouldBeInvalid_WhenPasswordIsTooShort()
    {
        var dto = new CreateUserDto
        {
            FirstName = "Juan",
            LastName = "Perez",
            Email = "juan@example.com",
            Password = "1234567",
            RoleId = 2
        };

        var results = Validate(dto);

        Assert.Contains(results, result =>
            result.MemberNames.Contains(nameof(CreateUserDto.Password)));
    }

    [Fact]
    public void ShouldBeInvalid_WhenRoleIdIsOutOfRange()
    {
        var dto = new CreateUserDto
        {
            FirstName = "Juan",
            LastName = "Perez",
            Email = "juan@example.com",
            Password = "Password123",
            RoleId = 4
        };

        var results = Validate(dto);

        Assert.Contains(results, result =>
            result.MemberNames.Contains(nameof(CreateUserDto.RoleId)));
    }
}
