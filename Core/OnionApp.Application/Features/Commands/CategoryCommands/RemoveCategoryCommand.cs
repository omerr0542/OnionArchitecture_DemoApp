using MediatR;
using OnionApp.Application.Base;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace OnionApp.Application.Features.Commands.CategoryCommands
{
    public class RemoveCategoryCommand(int id) : IRequest<BaseResult<object>>
    {
        public int Id { get; set; } = id;
    }
}
