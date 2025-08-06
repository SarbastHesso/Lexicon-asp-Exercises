using System.ComponentModel.DataAnnotations;

namespace Companies.API.DTOs
{
    public record EmployeeDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }
        public string Position { get; set; }

    }
}
