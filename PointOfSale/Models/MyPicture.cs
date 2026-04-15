using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PointOfSale.Models
{
    public class MyPicture
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string FileName { get; set; }
        public byte[] Data { get; set; }
    }
}
