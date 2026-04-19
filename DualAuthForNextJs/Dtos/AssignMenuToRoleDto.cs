namespace AppIdentity.Dtos
{
    public class AssignMenuToRoleDto
    {
        public int RoleId { get; set; }
        public List<int> MenuOptionIds { get; set; }
    }
}
