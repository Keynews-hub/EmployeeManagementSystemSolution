using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseLibrary.Reponse
{
    public record GeneralResponse(bool flag, string Message = null!);
}
