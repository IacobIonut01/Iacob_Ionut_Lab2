using System.ComponentModel.DataAnnotations;

namespace Iacob_Ionut_Lab2.Models
{
    public class Publisher
    {
        public int ID { get; set; }
        public string PublisherName { get; set; }

        [ScaffoldColumn(false)]
        public ICollection<Book>? Books { get; set; }
    }
}
