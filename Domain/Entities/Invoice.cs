using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Domain.Entities
{
    public class Invoice
    {
        public string name { get; set; }
        public string invoiceNumber { get; set; }
        public string nextInvoice { get; set; }
        public DateTime date { get; set; }
        public string pattern { get; set; }
        public int currentValue { get; set; }

        public Invoice(string pattern, int currentValue)
        {
            this.pattern = pattern;
            this.currentValue = currentValue;
            date = DateTime.Now;

            invoiceNumber = FormatInvoice(pattern, currentValue);
            nextInvoice = FormatInvoice(pattern, currentValue + 1);
        }

        private string FormatInvoice(string pattern, int value)
        {
            pattern = pattern.ToLower();
            var result = pattern
                .Replace("{year}", DateTime.Now.Year.ToString())
                .Replace("{yyyy}", DateTime.Now.Year.ToString())
                .Replace("{month}", DateTime.Now.Month.ToString("D2"))
                .Replace("{mm}", DateTime.Now.Month.ToString("D2"))
                .Replace("{day}", DateTime.Now.Day.ToString("D2"))
                .Replace("{dd}", DateTime.Now.Day.ToString("D2"));

            result = Regex.Replace(result, @"\{number:(\d+)\}", m => value.ToString($"D{m.Groups[1].Value}"));

            return result;
        }
    }
}
