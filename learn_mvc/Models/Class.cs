using System.ComponentModel.DataAnnotations;

namespace learn_mvc.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public int Age { get; set; }

        public string Department { get; set; }
    }
}
