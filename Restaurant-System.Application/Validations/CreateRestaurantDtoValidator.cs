using FluentValidation;
using Restaurant_System.Application.Commands.CreateRestaurant;
using Restaurant_System.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_System.Application.Validations
{
    public class CreateRestaurantDtoValidator : AbstractValidator<CreateRestaurantCommand>
    {
        public CreateRestaurantDtoValidator()
        {
            RuleFor(dto => dto.Name)
                .Length(3, 100);
            RuleFor(dto => dto.Description)
                .NotEmpty().WithMessage("Description is required");
            RuleFor(dto => dto.Category)
                .NotEmpty().WithMessage("Category is required");
            RuleFor(dto => dto.ContactEmail)
                .EmailAddress().WithMessage("Please insert valid email");
                
        }
    }
}
