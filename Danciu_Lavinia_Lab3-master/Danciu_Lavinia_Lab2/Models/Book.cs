using System.ComponentModel.DataAnnotations;

namespace Danciu_Lavinia_Lab2.Models
{

    
        public class Book
        {
            public int ID { get; set; }
            public string Title { get; set; } = "";

        
           public decimal Price { get; set; }
 
           /// [Display(Name = "Tipul cartii")]
     
           public int? GenreID { get; set; }
           public Genre? Genre { get; set; }
           public int? AuthorID { get; set; }
           public Author? Author { get; set; }

           public ICollection<Order>? Orders { get; set; }
        }
    }



