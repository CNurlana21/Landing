using System.ComponentModel.DataAnnotations;

namespace Landing.Areas.Admin.ViewModels.Employee
{
    public class UpdateEmployeeVM
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(30, ErrorMessage = "Name can not exceed 30 characters")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(30, ErrorMessage = "Ad 30 simvoldan asaqi ola bilmez")]
        [MinLength(3, ErrorMessage = "Ad en azi 4 simvol olmalidi")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(30, ErrorMessage = "Tesvir 30 simvoldan asaqi ola bilmez")]
        [MinLength(3, ErrorMessage = "Tesvir en azi 4 simvol olmalidi")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public int PositionId {  get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
