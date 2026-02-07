using FluentValidation.Results;
using System.ComponentModel.DataAnnotations;

namespace OnionApp.Application.Base
{
    public class BaseResult<T> 
    {
        public T Data { get; set; }
        public IList<Error> Errors { get; set; }
        public bool IsSuccess => Errors == null || !Errors.Any();

        public static BaseResult<T> Success(T data)
        {
            return new BaseResult<T> { Data = data };
        }

        public static BaseResult<T> Success()
        {
            return new BaseResult<T> { };
        }

        public static BaseResult<T> Failure(string errorMessage)
        {
            return new BaseResult<T>
            {
                Errors = new List<Error>
                {
                    new Error { ErrorMessage = errorMessage, PropertyName = "" }
                }
            };
        }



        public static BaseResult<T> Failure(IList<ValidationFailure> validationErrors)
        {
            var errors = (from error in validationErrors
                          select new Error
                          {
                              PropertyName = error.PropertyName,
                              ErrorMessage = error.ErrorMessage
                          }).ToList();

            return new BaseResult<T> { Errors = errors };
        }
    }

    public class Error
    {
        public string PropertyName { get; set; }
        public string ErrorMessage { get; set; }
    }
}
