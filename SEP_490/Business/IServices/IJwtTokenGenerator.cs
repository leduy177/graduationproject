using Model.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IJwtTokenGenerator
    {
        Task<string> GenerateToken(UserAccount user);
       
    }
}
