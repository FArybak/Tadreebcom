using Application.Common.Constants;
using FluentValidation;

namespace Application.Common.Models
{
    public sealed record PageRequest(int Page = 1, int PageSize = PagingDefaults.DefaultPageSize); //This request record is used to request a page of data from the database with 2 paerameters, how many pages and how many items in each page, defulte is 1 page and 12 items per page
                                                                                                   //It will be used as such || var request = new PageRequest(Page: 2, PageSize: 10); || or insted of typing the numbers by hand you can let the user enter the values through your UI and then pass them to the record.
                                                                                                   //SO the UI passes these values and the backend does the rest of the job
    public sealed class PageRequestValidator : AbstractValidator<PageRequest>
    {
        public PageRequestValidator()
        {
            RuleFor(x => x.Page).ValidPage();
            RuleFor(x => x.PageSize).ValidPageSize();
        }
    }
}