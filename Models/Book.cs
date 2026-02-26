using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BookLibrary.Models
{
    public class Book
    {
        public long Id { get; set; }
        public required string Title { get; set; }
        public required string IsbnNumber { get; set; }
        public long AuthorId { get; set; }
        public string? Description { get; set; }
    }
}