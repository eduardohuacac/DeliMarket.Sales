using DeliMarket.Sales.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliMarket.Sales.Application.Interface.Persistence
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
    }
}