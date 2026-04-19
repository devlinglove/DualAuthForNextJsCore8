using System.ComponentModel.DataAnnotations;

namespace DualAuthForNextJs.Entities
{
    public class UserGroupMenuOption
    {
        [Key]
        public int UserGroupMenuOptionId { get; set; }
        public int? UserGroupId { get; set; }
        public int? MenuOptionId { get; set; }
        public bool? IsArchived { get; set; }
        public bool? IsReadOnly { get; set; }
        public bool? IsDeleteAllowed { get; set; }
        public int? AccessTypeId { get; set; }

    }
}
