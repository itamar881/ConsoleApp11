using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ConsoleApp11
{
    internal class Todo
    {
        public int UserId { get; set; }
        public int Id { get; set; }
        [JsonPropertyName("title")]
        public string? Title { get; set; }
        public bool Completed { get; set; }
        [JsonIgnore]
        public string Details { get; set; }
    }
}
