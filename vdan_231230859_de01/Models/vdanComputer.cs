using System.ComponentModel.DataAnnotations;
namespace vdan_231230859_de01.Models
{
    public class vdanComputer
    {
        [Key]
        public int vdanComId { get; set; }


        public string? vdanComName { get; set; }
        public double vdanComPrice { get; set; }

        public string? vdanComImagine { get; set; }
        public bool vdanComStatus { get; set; }
        
    }
}
