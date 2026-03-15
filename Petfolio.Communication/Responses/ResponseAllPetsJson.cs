using System;
using System.Collections.Generic;
using System.Text;

namespace Petfolio.Communication.Responses
{
    public class ResponseAllPetsJson
    {
        public List<ResponseShortPetJson> Pets { get; set; } = [];
    }
}
