using PlantTracker.DTOs;
using PlantTracker.Model;

namespace PlantTracker.Extensions;

public static class MappingExtensions
{
    public static UserDto MakeSafe(this User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            BirthDate = user.BirthDate,
            FirstName = user.FirstName,
            LastName = user.LastName,
        };
    }
}
