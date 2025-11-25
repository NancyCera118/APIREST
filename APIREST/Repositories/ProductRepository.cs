using APIREST.Entities;
using APIREST.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Win32.SafeHandles;
using System.Data;

namespace APIREST.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly String _connectionString;
        public ProductRepository(IConfiguration configuration)
    
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }
        private SqlConnection CreateConnection() => new SqlConnection(_connectionString);


        public async Task<int> CreateAsync(ProductCreateDto dto)
        {
            using var conn = CreateConnection();
            var newIdObj = await conn.QuerySingleAsync<dynamic>(
                "usp_Productos_insert",
                new { dto.Name, dto.Description, dto.Price, dto.Category },
                commandType: System.Data.CommandType.StoredProcedure);
            int newId = Convert.ToInt32(newIdObj.NewId);
            return newId;

              
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = CreateConnection();
            await conn.ExecuteAsync(
                "usp_Productos_Delete",
                new { Id = id },
                commandType: System.Data.CommandType.StoredProcedure);


               
        }

        public async Task<IEnumerable<Producto>> GetAllAsync()
        {
            using var conn = CreateConnection();
            var result =await conn.QueryAsync<Producto>(
                "usp_Productos_GetAll",
                commandType: System.Data.CommandType.StoredProcedure);
            return result;
        }

        public async Task<Producto?> GetByIdAsync(int id)
        {
            using var conn = CreateConnection();
            var result = await conn.QueryFirstOrDefaultAsync<Producto>(
            "usp_Productos_GetById",
            new { Id = id },
                commandType: System.Data.CommandType.StoredProcedure);
            return result;   
        }

        public async Task UpdateAsync(int id, ProductUpdateDto dto)
        {
            using var conn = CreateConnection();
            await conn.ExecuteAsync(
               "usp_Productos_Update",
               new { Id = id, dto.Name, dto.Description, dto.Price, dto.Category },
               commandType: System.Data.CommandType.StoredProcedure);
          
 

        }
    }
}
