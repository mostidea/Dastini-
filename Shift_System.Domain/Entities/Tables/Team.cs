using Shift_System.Domain.Common;

namespace Shift_System.Domain.Entities.Tables
{
    public class Team : BaseAuditableEntity
    {
        public Team()
        {
            Assignments_T = new HashSet<AssignList>();
            TeamEmployees_T = new HashSet<TeamEmployee>();
        }
        //public string TeamName { get; set; }
        public string FileName { get; set; }
        public virtual ICollection<AssignList> Assignments_T { get; set; }
        public virtual ICollection<TeamEmployee> TeamEmployees_T { get; set; }
    }
}
