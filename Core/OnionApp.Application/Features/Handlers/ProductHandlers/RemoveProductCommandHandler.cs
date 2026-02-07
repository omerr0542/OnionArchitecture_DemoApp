using MediatR;
using OnionApp.Application.Base;
using OnionApp.Application.Contracts;
using OnionApp.Application.Features.Commands.ProductCommands;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Handlers.ProductHandlers
{
    public class RemoveProductCommandHandler(IRepository<Product> repository,
                                              IUnitOfWork unitOfWork)
                                        : IRequestHandler<RemoveProductCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(RemoveProductCommand request, CancellationToken cancellationToken)
        {
            var item = await repository.GetByIdAsync(request.Id);

            if (item == null)
            {
                return BaseResult<object>.Failure("Ürün Bulunamadı");
            }

            repository.Delete(item);

            var result = await unitOfWork.SaveChangesAsync();
            return result ? BaseResult<object>.Success() : BaseResult<object>.Failure("Ürün silinirken bir hata oluştu");
        }
    }
}
