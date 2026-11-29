using ErrorOr;
using FluentValidation.Results;

namespace Application.Common
{
    public static class ValidationExtensions
    {
        public static List<Error> ToErrors(this ValidationResult result) =>    //This code declares a public static method called ToErrors that returns a list of ErrorOr Error objects.
            result.Errors                                                      //The "this" keyword maked every ValidationResult object in my project to have a .ToErrors() action built right into it.
                .Select(e => Error.Validation(e.PropertyName, e.ErrorMessage)) //Go through each validation error in the ValidationResult and convert it into an Error object using the Error.Validation method, assining the property name and error message from the validation error.
                .ToList();
    }
}