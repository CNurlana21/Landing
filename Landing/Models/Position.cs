using Landing.Models.Base;

namespace Landing.Models
{
    public class Position:BaseEntity
    {
        public string Name {  get; set; }
        public List<Employee> Employees { get; set; }

    }
}
