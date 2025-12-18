using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORM_Bank.Models
{
    internal class Credit
    {
        public int Id { get; set; }
        public double Duration { get; set; }
        public double Amount { get; set; }
        public double Percentage { get; set; }
        //[ForeignKey(nameof(CreditType))]
        public int CreditTypeId { get; set; }
        public CreditType CreditType { get; set; }
        public override string ToString()
        {
            return $"{Id}. {Amount} , {Duration}, {Percentage}, {CreditType.Name}";
        }


    }
}
