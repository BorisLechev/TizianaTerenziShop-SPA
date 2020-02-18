namespace TizianaTerenzi.WebAPI.Middlewares
{
    using Microsoft.AspNetCore.Http;
    using System;
    using Microsoft.Extensions.DependencyInjection;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Services.Models;

    public class SeedNotesMiddleware
    {
        private readonly RequestDelegate _next;

        public SeedNotesMiddleware(RequestDelegate next)
        {
            this._next = next;
        }

        public async Task InvokeAsync(HttpContext context, IServiceProvider provider)
        {
            var noteService = provider.GetService<INotesService>();

            if (!noteService.Any())
            {
                var notes = new List<NoteServiceModel>();

                notes.Add(new NoteServiceModel { Name = "Malt" });
                notes.Add(new NoteServiceModel { Name = "Ebony wood" });
                notes.Add(new NoteServiceModel { Name = "Cacao Pod" });
                notes.Add(new NoteServiceModel { Name = "Vanilla" });
                notes.Add(new NoteServiceModel { Name = "Orchid" });
                notes.Add(new NoteServiceModel { Name = "White Orchid" });
                notes.Add(new NoteServiceModel { Name = "Magnolia" });
                notes.Add(new NoteServiceModel { Name = "Tonka Bean" });
                notes.Add(new NoteServiceModel { Name = "Sandalwood" });
                notes.Add(new NoteServiceModel { Name = "Sugar Cane" });
                notes.Add(new NoteServiceModel { Name = "Benzoin" });
                notes.Add(new NoteServiceModel { Name = "Hazelnut" });
                notes.Add(new NoteServiceModel { Name = "Orange" });
                notes.Add(new NoteServiceModel { Name = "Ginger" });
                notes.Add(new NoteServiceModel { Name = "Plum" });
                notes.Add(new NoteServiceModel { Name = "Fig" });
                notes.Add(new NoteServiceModel { Name = "Fig Leaf" });
                notes.Add(new NoteServiceModel { Name = "Pink Grapefruit" });
                notes.Add(new NoteServiceModel { Name = "Sage" });
                notes.Add(new NoteServiceModel { Name = "Red Sandalwood" });
                notes.Add(new NoteServiceModel { Name = "Jasmine" });
                notes.Add(new NoteServiceModel { Name = "Rose" });
                notes.Add(new NoteServiceModel { Name = "Bulgarian Rose" });
                notes.Add(new NoteServiceModel { Name = "Turkish Rose" });
                notes.Add(new NoteServiceModel { Name = "May Rose" });
                notes.Add(new NoteServiceModel { Name = "Saffron" });
                notes.Add(new NoteServiceModel { Name = "Orange Blossom" });
                notes.Add(new NoteServiceModel { Name = "Pomegranate" });
                notes.Add(new NoteServiceModel { Name = "Heather" });
                notes.Add(new NoteServiceModel { Name = "Patchouli" });
                notes.Add(new NoteServiceModel { Name = "Vetiver" });
                notes.Add(new NoteServiceModel { Name = "Leather" });
                notes.Add(new NoteServiceModel { Name = "Sea Water" });
                notes.Add(new NoteServiceModel { Name = "Labdanum" });
                notes.Add(new NoteServiceModel { Name = "Salt" });
                notes.Add(new NoteServiceModel { Name = "Sand" });
                notes.Add(new NoteServiceModel { Name = "White Nerium Oleander" });
                notes.Add(new NoteServiceModel { Name = "Broom" });
                notes.Add(new NoteServiceModel { Name = "Bergamot" });
                notes.Add(new NoteServiceModel { Name = "Green Mandarin" });
                notes.Add(new NoteServiceModel { Name = "Lemon" });
                notes.Add(new NoteServiceModel { Name = "Citruses" });
                notes.Add(new NoteServiceModel { Name = "Cloves" });
                notes.Add(new NoteServiceModel { Name = "Mango" });
                notes.Add(new NoteServiceModel { Name = "Lavender" });
                notes.Add(new NoteServiceModel { Name = "Caramel" });
                notes.Add(new NoteServiceModel { Name = "Myrhh" });
                notes.Add(new NoteServiceModel { Name = "Musk" });
                notes.Add(new NoteServiceModel { Name = "Cambodian Oud" });
                notes.Add(new NoteServiceModel { Name = "Indian Oud" });
                notes.Add(new NoteServiceModel { Name = "Laotian Oud" });
                notes.Add(new NoteServiceModel { Name = "Oud" });
                notes.Add(new NoteServiceModel { Name = "White Oud" });
                notes.Add(new NoteServiceModel { Name = "Coconut" });
                notes.Add(new NoteServiceModel { Name = "Pear" });
                notes.Add(new NoteServiceModel { Name = "Almond" });
                notes.Add(new NoteServiceModel { Name = "Tuberose" });
                notes.Add(new NoteServiceModel { Name = "Freesia" });
                notes.Add(new NoteServiceModel { Name = "White Hyacinth" });
                notes.Add(new NoteServiceModel { Name = "Hyacinth" });
                notes.Add(new NoteServiceModel { Name = "Coffee" });
                notes.Add(new NoteServiceModel { Name = "Opoponax" });
                notes.Add(new NoteServiceModel { Name = "Amber" });
                notes.Add(new NoteServiceModel { Name = "Honey" });
                notes.Add(new NoteServiceModel { Name = "Cedar" });
                notes.Add(new NoteServiceModel { Name = "Pine Tree" });
                notes.Add(new NoteServiceModel { Name = "Fir" });
                notes.Add(new NoteServiceModel { Name = "Spruce" });
                notes.Add(new NoteServiceModel { Name = "Cypress" });
                notes.Add(new NoteServiceModel { Name = "Canadian Balsam" });
                notes.Add(new NoteServiceModel { Name = "Pebbles" });
                notes.Add(new NoteServiceModel { Name = "Incense" });
                notes.Add(new NoteServiceModel { Name = "Violet" });
                notes.Add(new NoteServiceModel { Name = "Soil Tincture" });
                notes.Add(new NoteServiceModel { Name = "Woody Notes" });
                notes.Add(new NoteServiceModel { Name = "Juniper" });
                notes.Add(new NoteServiceModel { Name = "Juniper Berries" });
                notes.Add(new NoteServiceModel { Name = "Thyme" });
                notes.Add(new NoteServiceModel { Name = "Lime" });
                notes.Add(new NoteServiceModel { Name = "Ylang-Ylang" });
                notes.Add(new NoteServiceModel { Name = "Lily-of-the-valley" });
                notes.Add(new NoteServiceModel { Name = "White Lily" });
                notes.Add(new NoteServiceModel { Name = "Ozonic Notes" });
                notes.Add(new NoteServiceModel { Name = "Cardamom" });
                notes.Add(new NoteServiceModel { Name = "Black Pepper" });
                notes.Add(new NoteServiceModel { Name = "Pink Pepper" });
                notes.Add(new NoteServiceModel { Name = "Red Pepper" });
                notes.Add(new NoteServiceModel { Name = "Sichuan Pepper" });
                notes.Add(new NoteServiceModel { Name = "Green Pepper" });
                notes.Add(new NoteServiceModel { Name = "Passionfruit" });
                notes.Add(new NoteServiceModel { Name = "Peach" });
                notes.Add(new NoteServiceModel { Name = "Raspberry" });
                notes.Add(new NoteServiceModel { Name = "Cassis" });
                notes.Add(new NoteServiceModel { Name = "Heliotrope" });
                notes.Add(new NoteServiceModel { Name = "Wormwood" });
                notes.Add(new NoteServiceModel { Name = "Cognac" });
                notes.Add(new NoteServiceModel { Name = "Rum" });
                notes.Add(new NoteServiceModel { Name = "Rosemary" });
                notes.Add(new NoteServiceModel { Name = "Tobacco" });
                notes.Add(new NoteServiceModel { Name = "Myrtle" });
                notes.Add(new NoteServiceModel { Name = "Iris" });
                notes.Add(new NoteServiceModel { Name = "Orris" });
                notes.Add(new NoteServiceModel { Name = "Ash" });
                notes.Add(new NoteServiceModel { Name = "Slate" });
                notes.Add(new NoteServiceModel { Name = "Laurels" });
                notes.Add(new NoteServiceModel { Name = "Camphor" });
                notes.Add(new NoteServiceModel { Name = "Oak" });
                notes.Add(new NoteServiceModel { Name = "Olibanum" });
                notes.Add(new NoteServiceModel { Name = "Star Anise" });
                notes.Add(new NoteServiceModel { Name = "Anise" });
                notes.Add(new NoteServiceModel { Name = "Galbanum" });
                notes.Add(new NoteServiceModel { Name = "Cinnamon" });
                notes.Add(new NoteServiceModel { Name = "Carnation" });
                notes.Add(new NoteServiceModel { Name = "Cyclamen" });
                notes.Add(new NoteServiceModel { Name = "White Musk" });
                notes.Add(new NoteServiceModel { Name = "Cashmere Wood" });
                notes.Add(new NoteServiceModel { Name = "Birch" });
                notes.Add(new NoteServiceModel { Name = "Black currant" });
                notes.Add(new NoteServiceModel { Name = "Angelica" });
                notes.Add(new NoteServiceModel { Name = "Persimmon" });
                notes.Add(new NoteServiceModel { Name = "Cumin" });
                notes.Add(new NoteServiceModel { Name = "Palisander Rosewood" });
                notes.Add(new NoteServiceModel { Name = "Green Leaves" });
                notes.Add(new NoteServiceModel { Name = "Watery Notes" });
                notes.Add(new NoteServiceModel { Name = "Fern" });
                notes.Add(new NoteServiceModel { Name = "Mint" });
                notes.Add(new NoteServiceModel { Name = "Nettle" });
                notes.Add(new NoteServiceModel { Name = "Nutmeg" });
                notes.Add(new NoteServiceModel { Name = "White Currant" });
                notes.Add(new NoteServiceModel { Name = "Neroli" });
                notes.Add(new NoteServiceModel { Name = "Geranium" });
                notes.Add(new NoteServiceModel { Name = "Ambergris" });
                notes.Add(new NoteServiceModel { Name = "Civet" });
                notes.Add(new NoteServiceModel { Name = "Castoreum" });
                notes.Add(new NoteServiceModel { Name = "Red Fruits" });
                notes.Add(new NoteServiceModel { Name = "Powdery Notes" });
                notes.Add(new NoteServiceModel { Name = "Guaiac Wood" });
                notes.Add(new NoteServiceModel { Name = "Ambroxan" });
                notes.Add(new NoteServiceModel { Name = "Tolu Balsam" });
                notes.Add(new NoteServiceModel { Name = "Pineapple" });
                notes.Add(new NoteServiceModel { Name = "Apple" });
                notes.Add(new NoteServiceModel { Name = "Amyris" });
                notes.Add(new NoteServiceModel { Name = "Cypriol Oil" });
                notes.Add(new NoteServiceModel { Name = "Gurjan Balsam" });
                notes.Add(new NoteServiceModel { Name = "Cuprerus Esculentus" });
                notes.Add(new NoteServiceModel { Name = "Blackwood" });
                notes.Add(new NoteServiceModel { Name = "Lotus" });
                notes.Add(new NoteServiceModel { Name = "Tea" });
                notes.Add(new NoteServiceModel { Name = "Green Tea" });
                notes.Add(new NoteServiceModel { Name = "White Chocolate" });
                notes.Add(new NoteServiceModel { Name = "Floral Notes" });
                notes.Add(new NoteServiceModel { Name = "Sweet Notes" });
                notes.Add(new NoteServiceModel { Name = "Peony" });
                notes.Add(new NoteServiceModel { Name = "Osmanthus" });
                notes.Add(new NoteServiceModel { Name = "Camelia" });
                notes.Add(new NoteServiceModel { Name = "Coriander" });
                notes.Add(new NoteServiceModel { Name = "Oregano" });
                notes.Add(new NoteServiceModel { Name = "Pear Blossom" });
                notes.Add(new NoteServiceModel { Name = "Cabreuva" });
                notes.Add(new NoteServiceModel { Name = "Petigrain" });
                notes.Add(new NoteServiceModel { Name = "Absinthe" });
                notes.Add(new NoteServiceModel { Name = "Poppy" });
                notes.Add(new NoteServiceModel { Name = "Chestnut" });
                notes.Add(new NoteServiceModel { Name = "Dried Fruits" });
                notes.Add(new NoteServiceModel { Name = "Papaya" });
                notes.Add(new NoteServiceModel { Name = "Allspice" });
                notes.Add(new NoteServiceModel { Name = "Princess Tree" });
                notes.Add(new NoteServiceModel { Name = "Cotton Candy" });
                notes.Add(new NoteServiceModel { Name = "Elemi" });
                notes.Add(new NoteServiceModel { Name = "Tangerine" });

                await noteService.CreateNotesRangeAsync(notes);
            }

            await this._next(context);
        }
    }
}
