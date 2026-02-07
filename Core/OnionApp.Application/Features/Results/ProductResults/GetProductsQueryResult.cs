using OnionApp.Application.Features.Results.CategoryResults;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnionApp.Application.Features.Results.ProductResults
{
    public class GetProductsQueryResult
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public GetCategoriesQueryResult Category { get; set; } // Burada Category türünde değil GetCategoriesQueryResult türünde olmalı.
                                                               // Bunun sebebi şudur ki, Category nesnesiyle ilgili sadece gerekli olan bilgileri taşımak
                                                               // ve veri aktarımını optimize etmektir. Eğer Category türü kullanılsaydı,
                                                               // bu durumda Category ile ilgili tüm özellikler ve ilişkili veriler de taşınmak zorunda kalırdı.
                                                               // Bu da gereksiz veri yüküne ve performans sorunlarına yol açabilirdi.
                                                               // GetCategoriesQueryResult türü, sadece ihtiyaç duyulan bilgileri içerecek şekilde tasarlandığı için,
                                                               // veri aktarımı daha verimli hale gelir ve uygulamanın performansı artar.
    }
}
