using System.ComponentModel.DataAnnotations;

namespace lab3.Models
{
    public class bagsh
    {
        public int id { get; set; }
        public string? name { get; set; }


        public int? did { get; set; }
        public virtual degree? degree { get; set; }
    }
}
