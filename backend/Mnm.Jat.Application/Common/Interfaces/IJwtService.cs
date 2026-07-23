using Mnm.Jat.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Common.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
