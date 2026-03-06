using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicisSeidor
{
    public class Invoice
    {
        public int DocNum { get; set; }
        public DateTime DocDate { get; set; }
        public float DocTotal { get; set; }
        public string CardCode { get; set; }
        public bool IsPaid { get; set; }

        /*
        public Invoice(int docNum, DateTime docDate, float docTotal, string cardCode, bool isPaid)
        {
            DocNum = docNum;
            DocDate = docDate;
            DocTotal = docTotal;
            CardCode = cardCode;
            IsPaid = isPaid;
        }
        */
    }
}
