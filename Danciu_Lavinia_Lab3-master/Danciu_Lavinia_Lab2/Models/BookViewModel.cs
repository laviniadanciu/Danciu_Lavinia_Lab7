using System.ComponentModel.DataAnnotations;

namespace Danciu_Lavinia_Lab2.Models
{
    public class BookViewModel
    {
        public int ID { get; set; }
        public string Title { get; set; }
       /// <summary>
       /// [DisplayFormat(DataFormatString = "{0:F0}")]
       /// </summary>
        public decimal Price { get; set; }
        public string? FullName { get; set; }

    }
}
