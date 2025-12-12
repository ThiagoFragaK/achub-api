namespace achub_api.Application.DTOs;

public class GameDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Publisher { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public string? Genre { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateGameDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Publisher { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public string? Genre { get; set; }
}

public class UpdateGameDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Publisher { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public string? Genre { get; set; }
}

