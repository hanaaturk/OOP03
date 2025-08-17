using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Authentication;

public class BasicAuthenticationService : IAuthenticationService
{
    public bool AuthenticateUser(string userName, string password)
    {
        if(userName == "admin" && password == "P@ssw0rd")
        {
            return true;
        }
        return false;
    }

    public bool AuthorizeUser(string userName, string role)
    {
        if (userName == "admin" && role == "admin")
        {
            return true;
        }
        return false;
    }
}
