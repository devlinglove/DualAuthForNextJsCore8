using System.ComponentModel.DataAnnotations;

namespace DualAuthForNextJs.Entities
{
    public partial class UserGroup
    {
        [Key]
        public int UserGroupId { get; set; }
        public string UserGroupName { get; set; }
        public int? AspNetRoleId { get; set; }
        public bool? IsArchived { get; set; }

    }
}
