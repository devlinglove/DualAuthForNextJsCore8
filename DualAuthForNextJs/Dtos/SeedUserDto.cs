namespace AppIdentity.Dtos
{
    public sealed class SeedUserDto
    {
        public required string Email { get; init; }
        public required string UserName { get; init; }
        public required string DisplayName { get; init; }
        public required string Password { get; init; }
        public required List<string> Roles { get; init; }
    }
}
