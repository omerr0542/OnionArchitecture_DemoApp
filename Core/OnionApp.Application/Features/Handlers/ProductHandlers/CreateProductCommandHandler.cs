using FluentValidation;
using Mapster;
using MediatR;
using OnionApp.Application.Base;
using OnionApp.Application.Contracts;
using OnionApp.Application.Features.Commands.ProductCommands;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Handlers.ProductHandlers
{
    public class CreateProductCommandHandler (IRepository<Product> repository,
                                              IUnitOfWork unitOfWork,
                                              IValidator<Product> validator,
                                              IRepository<Category> categoryRepository)
        : IRequestHandler<CreateProductCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = request.Adapt<Product>();

            var category = await categoryRepository.GetByIdAsync(request.CategoryId);
            if (category == null)
            {
                return BaseResult<object>.Failure("İlgili Kategori Bulanamadı");
            }

            var validationResult = validator.Validate(product);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Failure(validationResult.Errors);
            }

            await repository.AddAsync(product);

            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success(product.Id)
                : BaseResult<object>.Failure("Ürün Oluşturulamadı.");
        }
    }
}
