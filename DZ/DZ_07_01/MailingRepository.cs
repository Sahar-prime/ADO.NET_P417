using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using MailingListApp.Models;

namespace MailingListApp.Data
{
    public class MailingRepository
    {
        private readonly string _connectionString;

        public MailingRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // Задание 1
        public int AddCountry(Country country)
        {
            const string 
                sql = "INSERT INTO Countries (Name) VALUES (@Name); SELECT CAST(SCOPE_IDENTITY() as int);";
            using (var db = CreateConnection())
            {
                return db.QuerySingle<int>(sql, country);
            }
        }

        public int AddCity(City city)
        {
            const string 
                sql = "INSERT INTO Cities (Name, CountryId) VALUES (@Name, @CountryId); SELECT CAST(SCOPE_IDENTITY() as int);";
            using (var db = CreateConnection())
            {
                return db.QuerySingle<int>(sql, city);
            }
        }

        public int AddCustomer(Customer customer)
        {
            const string sql = @"
                INSERT INTO Customers (FullName, BirthDate, Gender, Email, CityId) 
                VALUES (@FullName, @BirthDate, @Gender, @Email, @CityId); 
                SELECT CAST(SCOPE_IDENTITY() as int);";
            using (var db = CreateConnection())
            {
                return db.QuerySingle<int>(sql, customer);
            }
        }

        public int AddSection(Section section)
        {
            const string 
                sql = "INSERT INTO Sections (Name) VALUES (@Name); SELECT CAST(SCOPE_IDENTITY() as int);";
            using (var db = CreateConnection())
            {
                return db.QuerySingle<int>(sql, section);
            }
        }

        public int AddPromotionalItem(PromotionalItem item)
        {
            const string sql = @"
                INSERT INTO PromotionalItems (Title, SectionId, StartDate, EndDate) 
                VALUES (@Title, @SectionId, @StartDate, @EndDate); 
                SELECT CAST(SCOPE_IDENTITY() as int);";
            using (var db = CreateConnection())
            {
                return db.QuerySingle<int>(sql, item);
            }
        }

        // Задание 2
        public bool UpdateCountry(Country country)
        {
            const string sql = "UPDATE Countries SET Name = @Name WHERE Id = @Id;";
            using (var db = CreateConnection())
            {
                return db.Execute(sql, country) > 0;
            }
        }

        public bool UpdateCity(City city)
        {
            const string sql = "UPDATE Cities SET Name = @Name, CountryId = @CountryId WHERE Id = @Id;";
            using (var db = CreateConnection())
            {
                return db.Execute(sql, city) > 0;
            }
        }

        public bool UpdateCustomer(Customer customer)
        {
            const string sql = @"
                UPDATE Customers 
                SET FullName = @FullName, BirthDate = @BirthDate, Gender = @Gender, Email = @Email, CityId = @CityId 
                WHERE Id = @Id;";
            using (var db = CreateConnection())
            {
                return db.Execute(sql, customer) > 0;
            }
        }

        public bool UpdateSection(Section section)
        {
            const string sql = "UPDATE Sections SET Name = @Name WHERE Id = @Id;";
            using (var db = CreateConnection())
            {
                return db.Execute(sql, section) > 0;
            }
        }

        public bool UpdatePromotionalItem(PromotionalItem item)
        {
            const string sql = @"
                UPDATE PromotionalItems 
                SET Title = @Title, SectionId = @SectionId, StartDate = @StartDate, EndDate = @EndDate 
                WHERE Id = @Id;";
            using (var db = CreateConnection())
            {
                return db.Execute(sql, item) > 0;
            }
        }

        //Задание 3
        public bool DeleteCountry(int id)
        {
            const string sql = "DELETE FROM Countries WHERE Id = @Id;";
            using (var db = CreateConnection())
            {
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }

        public bool DeleteCity(int id)
        {
            const string sql = "DELETE FROM Cities WHERE Id = @Id;";
            using (var db = CreateConnection())
            {
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }

        public bool DeleteCustomer(int id)
        {
            const string sql = "DELETE FROM Customers WHERE Id = @Id;";
            using (var db = CreateConnection())
            {
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }

        public bool DeleteSection(int id)
        {
            const string sql = "DELETE FROM Sections WHERE Id = @Id;";
            using (var db = CreateConnection())
            {
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }

        public bool DeletePromotionalItem(int id)
        {
            const string sql = "DELETE FROM PromotionalItems WHERE Id = @Id;";
            using (var db = CreateConnection())
            {
                return db.Execute(sql, new { Id = id }) > 0;
            }
        }

        // Задание 4
        public IEnumerable<City> GetCitiesByCountry(int countryId)
        {
            const string sql = "SELECT * FROM Cities WHERE CountryId = @CountryId;";
            using (var db = CreateConnection())
            {
                return db.Query<City>(sql, new { CountryId = countryId });
            }
        }

        public IEnumerable<Section> GetSectionsByCustomer(int customerId)
        {
            const string sql = @"
                SELECT s.* 
                FROM Sections s
                INNER JOIN CustomerSections cs ON s.Id = cs.SectionId
                WHERE cs.CustomerId = @CustomerId;";
            using (var db = CreateConnection())
            {
                return db.Query<Section>(sql, new { CustomerId = customerId });
            }
        }

        public IEnumerable<PromotionalItem> GetPromotionalItemsBySection(int sectionId)
        {
            const string sql = "SELECT * FROM PromotionalItems WHERE SectionId = @SectionId;";
            using (var db = CreateConnection())
            {
                return db.Query<PromotionalItem>(sql, new { SectionId = sectionId });
            }
        }
    }
}
