using Core.Concretes.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utils.Wrappers;

namespace Core.Abstracts.IRepositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
    }
}
