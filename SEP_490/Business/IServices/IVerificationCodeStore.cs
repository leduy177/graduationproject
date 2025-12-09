using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IVerificationCodeStore
    {
        Task<string> IssueCodeAsync(string email, TimeSpan ttl);
        Task<bool> VerifyAsync(string email, string code, bool consume = true);
    }
}
