using Landing.Models.Base;

namespace Landing.Models
{
    public class Employee:BaseEntity
    {   public string Name { get; set; }
        public string Surname { get; set; }
        public string Description {  get; set; }

        public int PositionId{  get; set; }
        public Position Position { get; set; }
        public string? ImageUrl {  get; set; }
    }
}
