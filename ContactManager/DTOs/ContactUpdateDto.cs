namespace ContactManager.DTOs
{
    public record ContactUpdateDto(string Name, DateOnly DateOfBirth, bool Married, string Phone, decimal Salary);
}
