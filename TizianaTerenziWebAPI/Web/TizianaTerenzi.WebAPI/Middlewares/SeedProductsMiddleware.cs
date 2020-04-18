namespace TizianaTerenzi.WebAPI.Middlewares
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Services.Models;

    public class SeedProductsMiddleware
    {
        private readonly RequestDelegate _next;

        public SeedProductsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IServiceProvider provider)
        {
            var productsService = provider.GetService<IProductsService>();

            if (!productsService.Any())
            {
                var notesService = provider.GetService<INotesService>();
                var productTypesService = provider.GetService<IProductTypesService>();
                var fragranceGroupsService = provider.GetService<IFragranceGroupsService>();
                var products = new List<ProductServiceModel>();

                var ursaNotes = new string[] { "Nutmeg", "Elemi", "Dried Fruits", "Rum", "Patchouli", "Olibanum", "Incense", "Tobacco", "Vetiver", "Vanilla", "Leather", "Oud" };
                //var ursaTopNotes = new string[] { "Nutmeg", "Elemi", "Dried Fruits", "Rum" };
                //var ursaMiddleNotes = new string[] { "Patchouli", "Olibanum", "Incense", "Tobacco", "Vetiver" };
                //var ursaBaseNotes = new string[] { "Vanilla", "Leather", "Oud" };

                var ursa = new ProductServiceModel
                {
                    Name = "Ursa",
                    Description = "The story of this fragrance originates around Lake Como. A body of water in which the changing moon and the Ursa Major lying above the high mountains were reflected.Ursa Major is an oriental fragrance with soft aromatic freshness.A burst of crisp, green elemi contrasts with nutmeg, dried fruits and rhum.This gives way to an intense, woody heart of patchouli, incense and tobacco blended with vetiver and olibanum.Softened by an unexpected base of vanilla with strong oud buaya, leather and agarwood, this contemporary scent comes to life with an invigorating, warm aroma.",
                    Price = 240.00M,
                    Picture = "https://res.cloudinary.com/pictures-storage/image/upload/v1587155007/product_images/jzj0b2dssfni4vqwsx4s.jpg",
                    ProductTypeId = productTypesService.FindByNameAsync("Fragrance").Id,
                    FragranceGroupId = fragranceGroupsService.FindByNameAsync("Oriental Spicy").Id,
                    Notes = notesService
                    .GetAllNotes()
                    .Where(note => ursaNotes.Contains(note.Name))
                    .Select(note => new NoteServiceModel { Id = note.Id, Name = note.Name })
                    .ToList(),
                    //TopNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => ursaTopNotes.Contains(note.Name))
                    //.Select(note => new TopNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //MiddleNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => ursaMiddleNotes.Contains(note.Name))
                    //.Select(note => new MiddleNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //BaseNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => ursaBaseNotes.Contains(note.Name))
                    //.Select(note => new BaseNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    YearOfManufacture = 2015
                };

                products.Add(ursa);

                var porporaNotes = new string[] { "Rose", "Raspberry", "Cinnamon", "Cloves", "Bulgarian Rose", "Poppy", "Incense", "Patchouli", "Nutmeg", "Benzoin", "Amber", "Musk", "Myrrh" };
                //var porporaTopNotes = new string[] { "Rose", "Raspberry", "Cinnamon", "Cloves" };
                //var porporaMiddleNotes = new string[] { "Bulgarian Rose", "Poppy", "Incense", "Patchouli" };
                //var porporaBaseNotes = new string[] { "Nutmeg", "Benzoin", "Amber", "Musk", "Myrrh" };

                var porpora = new ProductServiceModel
                {
                    Name = "Porpora",
                    Description = "The inspiration behind this fragrance goes back to Paolo and Tiziana's childhood memories of time spent with their grandfather at their childhood house, watching Guglielmo pick the roses of their beautiful garden, and use them to make his precious absolutes, with wisdom and patience. It is on one of those nights that they saw a Super Moon, flaming and majestic, burst out from behind the flowery hillside. This creation was inspired by the magnificence of the famous Red Moon which sometimes leaps out, in a sudden fiery ball of light, from behind the horizon.",
                    Price = 280.00M,
                    Picture = "https://res.cloudinary.com/pictures-storage/image/upload/v1587154913/product_images/pk8iwucolkpqbwxn2tsi.jpg",
                    ProductTypeId = productTypesService.FindByNameAsync("Fragrance").Id,
                    FragranceGroupId = fragranceGroupsService.FindByNameAsync("Oriental Floral").Id,
                    Notes = notesService
                    .GetAllNotes()
                    .Where(note => porporaNotes.Contains(note.Name))
                    .Select(note => new NoteServiceModel { Id = note.Id, Name = note.Name })
                    .ToList(),
                    //TopNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => porporaTopNotes.Contains(note.Name))
                    //.Select(note => new TopNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //MiddleNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => porporaMiddleNotes.Contains(note.Name))
                    //.Select(note => new MiddleNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //BaseNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => porporaBaseNotes.Contains(note.Name))
                    //.Select(note => new BaseNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    YearOfManufacture = 2017
                };

                products.Add(porpora);

                var caputMundiNotes = new string[] { "Bulgarian Rose", "Iris", "Lily-of-the-valley", "Cabreuva", "Indian Oud", "Sandalwood", "Patchouli", "Saffron", "Orris", "Ambergris", "Cedar", "Cashmere Wood", "Oud", "Cambodian Oud" };
                //var caputMundiTopNotes = new string[] { "Bulgarian Rose", "Iris", "Lily-of-the-valley", "Cabreuva" };
                //var caputMundiMiddleNotes = new string[] { "Indian Oud", "Sandalwood", "Patchouli", "Saffron", "Orris" };
                //var caputMundiBaseNotes = new string[] { "Ambergris", "Cedar", "Cashmere Wood", "Oud", "Cambodian Oud" };

                var caputMundi = new ProductServiceModel
                {
                    Name = "Caput Mundi",
                    Description = "For centuries the New Moon, that appears as a bright black circle, has been considered symbol of good luck and future prosperity; especially during the glorious era of the Roman Empire. Like every new beginning, even this time intervals defined by lunar cycles carried with them high hopes for the future and the possibility to make their wishes come true. This creation opens with a mellow and sweet flower note, where the precious Absolute of Bulgarian Rose echoes while paired to Rosa Tea and Lily of the Valley. This is when the invaluable Iris emerges, sustained by the strength of Cabreuva wood from Brazil.These regal and gentle head note lays on a brave heart created with Indian Black Oudh and Sandalwood, wisely blended with Red Patchouli. These woods find their strength thank to the echo of Orris(the most expensive ingredient of the perfumery) and Red Saffron from Sicily.This heart grows its roots on a base that is up to this regal wonder. It is only now that we can clearly sense the aphrodisiac push of Grey Amber, hugged by Cuban Cedar and Cashmere Wood.In the name of an extraordinary lasting we experince the imperial force of Vietnamese Agarwood and Cambodian Oudh. The everlasting strength of the City capital of the world enclosed in a drop of eternal regal beauty for true esthete of refined realities, with no time boundaries and without an end, just like the Black Moon cycle.",
                    Price = 280.00M,
                    Picture = "https://res.cloudinary.com/pictures-storage/image/upload/v1587154848/product_images/azjaq8oeeesmtwdg39s2.jpg",
                    ProductTypeId = productTypesService.FindByNameAsync("Fragrance").Id,
                    FragranceGroupId = fragranceGroupsService.FindByNameAsync("Woody").Id,
                    Notes = notesService
                    .GetAllNotes()
                    .Where(note => caputMundiNotes.Contains(note.Name))
                    .Select(note => new NoteServiceModel { Id = note.Id, Name = note.Name })
                    .ToList(),
                    //TopNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => caputMundiTopNotes.Contains(note.Name))
                    //.Select(note => new TopNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //MiddleNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => caputMundiMiddleNotes.Contains(note.Name))
                    //.Select(note => new MiddleNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //BaseNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => caputMundiBaseNotes.Contains(note.Name))
                    //.Select(note => new BaseNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    YearOfManufacture = 2018
                };

                products.Add(caputMundi);

                var eclixNotes = new string[] { "Almond", "Iris", "Vanilla", "Tangerine", "Lemon", "Lemon", "Violet", "White Lily", "Petitgrain", "Sandalwood", "Cedar", "Orris", "Musk", "Amber" };
                //var eclixTopNotes = new string[] { "Almond", "Iris", "Vanilla", "Tangerine", "Lemon" };
                //var eclixMiddleNotes = new string[] { "Lemon", "Violet", "White Lily", "Petitgrain" };
                //var eclixBaseNotes = new string[] { "Sandalwood", "Cedar", "Orris", "Musk", "Amber" };

                var eclix = new ProductServiceModel
                {
                    Name = "Eclix",
                    Description = "At the end of a warm, sun-kissed summer, Paolo and Tiziana encountered a Black Moon for the very first time. This particular eclipse terrified them, making them feel as though the darkness has swallowed their dear friend the Moon. Their grandfather immediately understood how they were feeling and held them in a warm and protective embrace. This unforgettable emotion was the spark that created Eclix, the fragrance of the Black Moon and of reassuring love. A new creation that joins the Luna Collection, where the fairy-tale element of memory explores the lines between magic and reality.",
                    Price = 280.00M,
                    Picture = "https://res.cloudinary.com/pictures-storage/image/upload/v1587155086/product_images/yfjznbcy6cobqrmixtzp.jpg",
                    ProductTypeId = productTypesService.FindByNameAsync("Fragrance").Id,
                    FragranceGroupId = fragranceGroupsService.FindByNameAsync("Floral Woody Musk").Id,
                    Notes = notesService
                    .GetAllNotes()
                    .Where(note => eclixNotes.Contains(note.Name))
                    .Select(note => new NoteServiceModel { Id = note.Id, Name = note.Name })
                    .ToList(),
                    //TopNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixTopNotes.Contains(note.Name))
                    //.Select(note => new TopNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //MiddleNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixMiddleNotes.Contains(note.Name))
                    //.Select(note => new MiddleNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //BaseNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixBaseNotes.Contains(note.Name))
                    //.Select(note => new BaseNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    YearOfManufacture = 2017
                };

                products.Add(eclix);

                var halleBoppNotes = new string[] { "Sage", "Sandalwood", "Musk", "Ambergris", "Labdanum", "Geranium", "Patchouli", "Vanilla", "Nutmeg", "Cinnamon", "Lemon" };
                //var eclixTopNotes = new string[] { "Almond", "Iris", "Vanilla", "Tangerine", "Lemon" };
                //var eclixMiddleNotes = new string[] { "Lemon", "Violet", "White Lily", "Petitgrain" };
                //var eclixBaseNotes = new string[] { "Sandalwood", "Cedar", "Orris", "Musk", "Amber" };

                var halleBopp = new ProductServiceModel
                {
                    Name = "Halle Bopp",
                    Description = "A celestial scent inspired by the Hale Bopp comet, this Tiziana Terenzi perfume encapsulates the meteor's supposed lucky qualities. Based upon a strong and warming cashmere, the extrait de parfum is imbued with the delectable qualities of vanilla through to traditional musk and patchouli.",
                    Price = 360.00M,
                    Picture = "https://res.cloudinary.com/pictures-storage/image/upload/v1587155225/product_images/cwcxaqnhajoioaakd8r0.jpg",
                    ProductTypeId = productTypesService.FindByNameAsync("Fragrance").Id,
                    FragranceGroupId = fragranceGroupsService.FindByNameAsync("Woody Spicy").Id,
                    Notes = notesService
                    .GetAllNotes()
                    .Where(note => halleBoppNotes.Contains(note.Name))
                    .Select(note => new NoteServiceModel { Id = note.Id, Name = note.Name })
                    .ToList(),
                    //TopNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixTopNotes.Contains(note.Name))
                    //.Select(note => new TopNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //MiddleNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixMiddleNotes.Contains(note.Name))
                    //.Select(note => new MiddleNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //BaseNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixBaseNotes.Contains(note.Name))
                    //.Select(note => new BaseNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    YearOfManufacture = 2019
                };

                products.Add(halleBopp);

                var tempelNotes = new string[] { "Indian Oud", "Ambergris", "Cambodian Oud", "Narcissus", "Lily-of-the-valley", "Magnolia" };
                //var eclixTopNotes = new string[] { "Almond", "Iris", "Vanilla", "Tangerine", "Lemon" };
                //var eclixMiddleNotes = new string[] { "Lemon", "Violet", "White Lily", "Petitgrain" };
                //var eclixBaseNotes = new string[] { "Sandalwood", "Cedar", "Orris", "Musk", "Amber" };

                var tempel = new ProductServiceModel
                {
                    Name = "Tempel",
                    Description = "Inspired by a visiting comet that appears only once every decade, this Tiziana Terenzi perfume encapsulates the mystery and hypnotic power of the Tempel comet. Composed of a multitude of feminine florals and endlessly seductive amber, this perfume is for a powerful woman who wants a fragrance to match.",
                    Price = 360.00M,
                    Picture = "https://res.cloudinary.com/pictures-storage/image/upload/v1587154960/product_images/szva8o1w5pxkzs3olu3j.jpg",
                    ProductTypeId = productTypesService.FindByNameAsync("Fragrance").Id,
                    FragranceGroupId = fragranceGroupsService.FindByNameAsync("Oriental Floral").Id,
                    Notes = notesService
                    .GetAllNotes()
                    .Where(note => tempelNotes.Contains(note.Name))
                    .Select(note => new NoteServiceModel { Id = note.Id, Name = note.Name })
                    .ToList(),
                    //TopNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixTopNotes.Contains(note.Name))
                    //.Select(note => new TopNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //MiddleNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixMiddleNotes.Contains(note.Name))
                    //.Select(note => new MiddleNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //BaseNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixBaseNotes.Contains(note.Name))
                    //.Select(note => new BaseNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    YearOfManufacture = 2019
                };

                products.Add(tempel);

                var orionNotes = new string[] { "Incense", "Amber", "Agarwood", "Musk", "Cedar", "Patchouli", "Birch", "Jasmine", "Thyme", "Bergamot", "Red currant", "Apple", "Pineapple" };
                //var eclixTopNotes = new string[] { "Almond", "Iris", "Vanilla", "Tangerine", "Lemon" };
                //var eclixMiddleNotes = new string[] { "Lemon", "Violet", "White Lily", "Petitgrain" };
                //var eclixBaseNotes = new string[] { "Sandalwood", "Cedar", "Orris", "Musk", "Amber" };

                var orion = new ProductServiceModel
                {
                    Name = "Orion",
                    Description = "Orion is an intense, spicy Extrait de Parfum. Strong yet delicate, this luxury fragrance blends the sweetness of pineapple and crispy apple with spicy notes of thyme and patchouli. At the base, warm amber, musk and agarwood round out this breathtaking fragrance.",
                    Price = 240.00M,
                    Picture = "https://res.cloudinary.com/pictures-storage/image/upload/v1587154396/product_images/ct8poffcvotrkrbc0rbd.jpg",
                    ProductTypeId = productTypesService.FindByNameAsync("Fragrance").Id,
                    FragranceGroupId = fragranceGroupsService.FindByNameAsync("Floral Woody Musk").Id,
                    Notes = notesService
                    .GetAllNotes()
                    .Where(note => orionNotes.Contains(note.Name))
                    .Select(note => new NoteServiceModel { Id = note.Id, Name = note.Name })
                    .ToList(),
                    //TopNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixTopNotes.Contains(note.Name))
                    //.Select(note => new TopNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //MiddleNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixMiddleNotes.Contains(note.Name))
                    //.Select(note => new MiddleNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    //BaseNotes = notesService
                    //.GetAllNotes()
                    //.Where(note => eclixBaseNotes.Contains(note.Name))
                    //.Select(note => new BaseNoteServiceModel { Id = note.Id, Name = note.Name })
                    //.ToList(),
                    YearOfManufacture = 2015
                };

                products.Add(orion);

                await productsService.CreateProductsRangeAsync(products);
            }

            await this._next(context);
        }
    }
}
