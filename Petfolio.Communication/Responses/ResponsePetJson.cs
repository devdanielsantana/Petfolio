using Petfolio.Communication.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Petfolio.Communication.Responses
{
    public class ResponsePetJson
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public DateTime Birthday { get; set; }

        public PetType Type { get; set; }
    }
}
