using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_System.Application.Commands.CreateRestaurant
{
    public class CreateRestaurantCommand : IRequest<int>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        // [Required(ErrorMessage = "Insert a valid category")]
        public string Category { get; set; } = default!;
        public bool HasDelivery { get; set; }
        //[EmailAddress(ErrorMessage = "please provide a valid email address")]
        public string? ContactEmail { get; set; }
        [Phone(ErrorMessage = "Please provide a valid phone number")]
        public string? ContactNumber { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? PostalCode { get; set; }
    }
}
