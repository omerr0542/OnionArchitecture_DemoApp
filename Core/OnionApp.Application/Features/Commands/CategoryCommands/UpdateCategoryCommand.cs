using MediatR;
using OnionApp.Application.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnionApp.Application.Features.Commands.CategoryCommands
{
    // IRequest<BaseResult<object>> kullanılmasının sebebi, bu komutun bir sonuç döndürmesini bekliyoruz.
    // İlgili dönüş tipi BaseResult<object> olarak belirlenmiştir.
    public class UpdateCategoryCommand : IRequest<BaseResult<object>>
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
