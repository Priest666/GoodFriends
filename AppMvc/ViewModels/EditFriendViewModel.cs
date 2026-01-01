using System.ComponentModel.DataAnnotations;
using AppMvc.SeidoHelpers;
using Newtonsoft.Json;
using Models.DTO;
using Models.Interfaces;

namespace AppMvc.ViewModels
{
    public class EditFriendViewModel
    {
        public string PageHeader { get; set; } = "Edit details of a friend";

        public ModelValidationResult ValidationResult { get; set; } = new ModelValidationResult(false, null, null);

        public FriendVM FriendInput { get; set; } = new FriendVM();

        public class FriendVM
        {
            public Guid FriendId { get; set; }

            [Required(ErrorMessage = "You must provide a first name")]
            public string FirstName { get; set; }

            [Required(ErrorMessage = "You must provide a last name")]
            public string LastName { get; set; }

            public string Email { get; set; }
            public DateTime? Birthday { get; set; }

            public AddressVM Address { get; set; } = new AddressVM();
            public List<PetVM> Pets { get; set; } = new List<PetVM>();
            public List<QuoteVM> Quotes { get; set; } = new List<QuoteVM>();

            public FriendVM() { }

            public FriendVM(IFriend model)
            {
                FriendId = model.FriendId;
                FirstName = model.FirstName;
                LastName = model.LastName;
                Email = model.Email;
                Birthday = model.Birthday;

                Address = new AddressVM(model.Address);
                Pets = model.Pets?.Select(p => new PetVM(p)).ToList();
                Quotes = model.Quotes?.Select(q => new QuoteVM(q)).ToList();
            }

            public IFriend UpdateModel(IFriend model)
            {
                model.FirstName = this.FirstName;
                model.LastName = this.LastName;
                model.Email = this.Email;
                model.Birthday = this.Birthday;
                return model;
            }
        }

        public class AddressVM
        {
            public Guid AddressId { get; set; }

            [Required(ErrorMessage = "You must provide an address")]
            public string StreetAddress { get; set; }

            [Range (10000, 100000, ErrorMessage = "You must provide a number between 10000 and 100000")]
            public int ZipCode { get; set; }

            [Required(ErrorMessage = "You must provide a city")]
            public string City { get; set; }

            [Required(ErrorMessage = "You must provide a country")]
            public string Country { get; set; }

            public AddressVM() { }

            public AddressVM(IAddress model)
            {
                if (model == null) 
                    return;

                AddressId = model.AddressId;
                StreetAddress = model.StreetAddress;
                ZipCode = model.ZipCode;
                City = model.City;
                Country = model.Country;
            }

            public IAddress UpdateModel(IAddress model)
            {
                model.StreetAddress = this.StreetAddress;
                model.City = this.City;
                model.Country = this.Country;
                model.ZipCode = this.ZipCode;
                return model;
            }

            public AddressCuDto CreateCUdto() => new AddressCuDto()
            {
                AddressId = null,
                StreetAddress = this.StreetAddress,
                ZipCode = this.ZipCode,
                City = this.City,
                Country = this.Country
            };
        }

        public class PetVM
        {
            public Guid PetId { get; set; }
            public string Name { get; set; }
            public AnimalKind Kind { get; set; }
            public AnimalMood Mood { get; set; }
            public PetVM(){}

            public PetVM(IPet model)
            {
                PetId = model.PetId;
                Name = model.Name;
                Kind = model.Kind;
                Mood = model.Mood;
            }
        }   

        public class QuoteVM
        {
            public Guid QuoteId { get; set; }
            public string QuoteText { get; set; }
            public string Author { get; set; }
            public QuoteVM(){}

            public QuoteVM(IQuote model)
            {
                QuoteId = model.QuoteId;
                QuoteText = model.QuoteText;
                Author = model.Author;
            }
        }
    }
}
