using MediatR;
using OnionApp.Application.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnionApp.Application.Features.Commands.ProductCommands
{
    public class UpdateProductCommand : IRequest<BaseResult<object>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
    }
}
