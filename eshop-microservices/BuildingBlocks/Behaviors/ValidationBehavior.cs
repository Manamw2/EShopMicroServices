using BuildingBlocks.CQRS;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BuildingBlocks.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : ICommand<TResponse> 
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var context = new ValidationContext<TRequest>(request);
            var validatorsResults = await Task.WhenAll(validators.Select(x => x.ValidateAsync(context, cancellationToken)));
        
            var failures = validatorsResults.Where(v => v.Errors.Any()).SelectMany(v => v.Errors).ToList();
            if (failures.Any()) {
                throw new FluentValidation.ValidationException(failures);
            }
            return await next();
        }
    }
}
