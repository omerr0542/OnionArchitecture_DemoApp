using FluentValidation;
using Mapster;
using MediatR;
using OnionApp.Application.Base;
using OnionApp.Application.Contracts;
using OnionApp.Application.Features.Commands.ProductCommands;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Handlers.ProductHandlers
{
    public class UpdateProductCommandHandler(IRepository<Product> repository,
                                              IUnitOfWork unitOfWork,
                                              IValidator<Product> validator,
                                              IRepository<Category> categoryRepository)
                                        : IRequestHandler<UpdateProductCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await repository.GetByIdAsync(request.Id);

            if (product == null)
            {
                return BaseResult<object>.Failure("İlgili Ürün Bulanamadı");
            }

            var mappedProduct = request.Adapt(product);

            var category = await categoryRepository.GetByIdAsync(request.CategoryId);
            if (category == null)
            {
                return BaseResult<object>.Failure("İlgili Kategori Bulanamadı");
            }

            var validationResult = await validator.ValidateAsync(mappedProduct);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Failure(validationResult.Errors);
            }

            repository.Update(mappedProduct);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() :
                            BaseResult<object>.Failure("Ürün Güncellenemedi");
        }
    }
}
