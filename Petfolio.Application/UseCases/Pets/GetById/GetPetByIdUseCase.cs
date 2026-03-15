using Petfolio.Communication.Enums;
using Petfolio.Communication.Responses;

namespace Petfolio.Application.UseCases.Pets.GetById
{
    public class GetPetByIdUseCase
    {
        public ResponsePetJson Execute(int id)
        {
            return new ResponsePetJson
            {
                Id = id,
                Name = "Rex",
                Birthday = new DateTime(year: 2018, month: 5, day: 20),
                Type = PetType.Dog
            };
        }
    }
}
