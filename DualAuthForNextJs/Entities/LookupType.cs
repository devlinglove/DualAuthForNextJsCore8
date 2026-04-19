using System.ComponentModel.DataAnnotations;

namespace DualAuthForNextJs.Entities
{
    public class LookupType
    {
        [Key]
        public int LookupTypeId { get; set; }
        public string LookupTypeText { get; set; }
        public bool? IsLocked { get; set; }
        public bool? IsArchived { get; set; }
        
    }
}
