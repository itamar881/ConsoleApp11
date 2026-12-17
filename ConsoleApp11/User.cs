using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ConsoleApp2
{
    internal class User
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public Address? Address { get; set; }
    }
}