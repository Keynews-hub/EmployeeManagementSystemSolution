using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseLibrary.Reponse
{
   public record LoginResponse (bool flag, string Message = null!, string Token = null!, string RefreshToken = null!);
}
