using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Address
    {
        public string? Street { get; set; }
        public string? Suite { get; set; }
        public string? City { get; set; }
        public int Zipcode { get; set; }
        public Geos Geo { get; set; }
    }
}