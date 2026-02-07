using FluentValidation;
using Mapster;
using MediatR;
using OnionApp.Application.Base;
using OnionApp.Application.Contracts;
using OnionApp.Application.Features.Commands.CategoryCommands;
using OnionApp.Domain.Entities;

namespace OnionApp.Application.Features.Handlers.CategoryHandlers
{
    public class UpdateCategoryCommandHandler(IRepository<Category> repository,
                                                IUnitOfWork unitOfWork,
                                                IValidator<Category> validator
                            ) : IRequestHandler<UpdateCategoryCommand, BaseResult<object>>
    {
        public async Task<BaseResult<object>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await repository.GetByIdAsync(request.Id);

            if (category == null)
            {
                return BaseResult<object>.Failure("Kategori Bulunamadı.");
            }

            category = request.Adapt(category);

            var validationResult = await validator.ValidateAsync(category);

            if (!validationResult.IsValid)
            {
                return BaseResult<object>.Failure(validationResult.Errors);
            }

            repository.Update(category);
            var result = await unitOfWork.SaveChangesAsync();

            return result ? BaseResult<object>.Success() : BaseResult<object>.Failure("Kategori Güncellenemedi.");
        }
    }
}
