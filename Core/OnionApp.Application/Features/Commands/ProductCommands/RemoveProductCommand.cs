using MediatR;
using OnionApp.Application.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnionApp.Application.Features.Commands.ProductCommands
{
    public class RemoveProductCommand(int id) : IRequest<BaseResult<object>>
    {
        public int Id { get; set; } = id;
    }
}
