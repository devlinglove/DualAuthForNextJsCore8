using System.ComponentModel.DataAnnotations;

namespace DualAuthForNextJs.Entities
{
    public class UserMenuOptionRole
    {
        [Key]
        public int UserMenuOptionRoleId { get; set; }
        public int MenuOptionId { get; set; }
        public int AspNetRoleId { get; set; }
        public bool? IsArchived { get; set; }
    }
}
