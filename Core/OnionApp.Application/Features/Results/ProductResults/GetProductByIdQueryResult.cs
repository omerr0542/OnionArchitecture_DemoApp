using OnionApp.Application.Features.Results.CategoryResults;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnionApp.Application.Features.Results.ProductResults
{
    public class GetProductByIdQueryResult
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public GetCategoriesQueryResult Category { get; set; }
    }
}
