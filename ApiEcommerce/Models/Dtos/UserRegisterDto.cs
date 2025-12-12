using System;

namespace ApiEcommerce.Models.Dtos;

public class UserRegisterDto
{
    public string? Id { get; set; }
    public required string Name { get; set; }
    public string? UserName { get; set; }

    public required string Password { get; set; }

    public string? Role { get; set; }
}
