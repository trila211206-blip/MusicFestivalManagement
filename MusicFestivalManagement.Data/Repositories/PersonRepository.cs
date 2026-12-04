
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MusicFestivalManagement.Data.Database;
using MusicFestivalManagement.Data.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace MusicFestivalManagement.Data.Repositories
{
    // Handles SQL operations related to people.
    public class PersonRepository
    {
        // Counts all person records.
        public async Task<int> CountPersonsAsync()
        {
            using var connection =
                DatabaseConnection.CreateConnection();

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            command.CommandText =
                "SELECT COUNT(*) FROM dbo.Persons";

            object? result =
                await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        // Retrieves all people for the Windows Forms table.
        public async Task<List<PersonListItem>> GetAllPersonsAsync()
        {
            var persons = new List<PersonListItem>();

            using var connection =
                DatabaseConnection.CreateConnection();

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT PersonID, [Name], Telephone, Email, [Role]
                FROM dbo.Persons
                ORDER BY PersonID";

            using var reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var person = new PersonListItem
                {
                    PersonID = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Telephone = reader.GetString(2),
                    Email = reader.GetString(3),
                    Role = reader.GetString(4)
                };

                persons.Add(person);
            }

            return persons;
        }

        // Retrieves people belonging to a specific role.
        public async Task<List<PersonListItem>> GetPersonsByRoleAsync(
            string role)
        {
            var persons = new List<PersonListItem>();

            using var connection =
                DatabaseConnection.CreateConnection();

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            // Use a parameter to prevent SQL injection.
            command.CommandText = @"
                SELECT PersonID, [Name], Telephone, Email, [Role]
                FROM dbo.Persons
                WHERE [Role] = @Role
                ORDER BY PersonID";

            command.Parameters.Add(
                "@Role",
                System.Data.SqlDbType.NVarChar,
                12).Value = role;

            using var reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var person = new PersonListItem
                {
                    PersonID = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Telephone = reader.GetString(2),
                    Email = reader.GetString(3),
                    Role = reader.GetString(4)
                };

                persons.Add(person);
            }

            return persons;
        }


        // Retrieves available music genres from SQL Server.
        public async Task<List<string>> GetGenresAsync()
        {
            var genres = new List<string>();

            using var connection =
                DatabaseConnection.CreateConnection();

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            command.CommandText =
                "SELECT GenreName FROM dbo.Genres ORDER BY GenreName";

            using var reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                genres.Add(reader.GetString(0));
            }

            return genres;
        }

        // Saves a performer and their genres in one transaction.
        public async Task<int> AddPerformerAsync(Performer performer)
        {
            using var connection =
                DatabaseConnection.CreateConnection();

            await connection.OpenAsync();

            // All inserts must succeed or all changes are rolled back.
            using var transaction = connection.BeginTransaction();

            try
            {
                // Step 1: Insert common person information.
                using var personCommand = connection.CreateCommand();
                personCommand.Transaction = transaction;

                personCommand.CommandText = @"
                    INSERT INTO dbo.Persons
                        ([Name], Telephone, Email, [Role])
                    OUTPUT INSERTED.PersonID
                    VALUES
                        (@Name, @Telephone, @Email, N'Performer');";

                personCommand.Parameters.Add(
                    "@Name", System.Data.SqlDbType.NVarChar, 100
                ).Value = performer.Name;

                personCommand.Parameters.Add(
                    "@Telephone", System.Data.SqlDbType.NVarChar, 20
                ).Value = performer.Telephone;

                personCommand.Parameters.Add(
                    "@Email", System.Data.SqlDbType.NVarChar, 255
                ).Value = performer.Email;

                int personId = Convert.ToInt32(
                    await personCommand.ExecuteScalarAsync());

                // Step 2: Insert the performance fee.
                using var performerCommand = connection.CreateCommand();
                performerCommand.Transaction = transaction;

                performerCommand.CommandText = @"
                    INSERT INTO dbo.Performers (PersonID, Fee)
                    VALUES (@PersonID, @Fee);";

                performerCommand.Parameters.Add(
                    "@PersonID", System.Data.SqlDbType.Int
                ).Value = personId;

                var feeParameter = performerCommand.Parameters.Add(
                    "@Fee", System.Data.SqlDbType.Decimal);

                feeParameter.Precision = 12;
                feeParameter.Scale = 2;
                feeParameter.Value = performer.Fee;

                await performerCommand.ExecuteNonQueryAsync();

                // Step 3: Link selected genres to the performer.
                foreach (string genre in performer.Genres)
                {
                    using var genreCommand = connection.CreateCommand();
                    genreCommand.Transaction = transaction;

                    genreCommand.CommandText = @"
                        INSERT INTO dbo.PerformerGenres
                            (PersonID, GenreID)
                        SELECT @PersonID, GenreID
                        FROM dbo.Genres
                        WHERE GenreName = @GenreName;";

                    genreCommand.Parameters.Add(
                        "@PersonID", System.Data.SqlDbType.Int
                    ).Value = personId;

                    genreCommand.Parameters.Add(
                        "@GenreName", System.Data.SqlDbType.NVarChar, 80
                    ).Value = genre;

                    int rows = await genreCommand.ExecuteNonQueryAsync();

                    if (rows != 1)
                    {
                        throw new InvalidOperationException(
                            "Invalid music genre: " + genre);
                    }
                }

                // Commit only after every insert succeeds.
                transaction.Commit();

                return personId;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
                when (ex.Number is 2601 or 2627)
            {
                transaction.Rollback();

                throw new InvalidOperationException(
                    "This email address already exists.", ex);
            }
            catch
            {
                // Prevent incomplete performer records.
                transaction.Rollback();
                throw;
            }
        }

        // Saves a new crew member using a SQL transaction.
        public async Task<int> AddCrewAsync(Crew crew)
        {
            using var connection =
                DatabaseConnection.CreateConnection();

            await connection.OpenAsync();

            using var transaction =
                connection.BeginTransaction();

            try
            {
                // Insert common person information.
                using var personCommand =
                    connection.CreateCommand();

                personCommand.Transaction = transaction;

                personCommand.CommandText = @"
                    INSERT INTO dbo.Persons
                        ([Name], Telephone, Email, [Role])
                    OUTPUT INSERTED.PersonID
                    VALUES
                        (@Name, @Telephone, @Email, N'Crew');";

                personCommand.Parameters.Add(
                    "@Name", System.Data.SqlDbType.NVarChar, 100
                ).Value = crew.Name;

                personCommand.Parameters.Add(
                    "@Telephone", System.Data.SqlDbType.NVarChar, 20
                ).Value = crew.Telephone;

                personCommand.Parameters.Add(
                    "@Email", System.Data.SqlDbType.NVarChar, 255
                ).Value = crew.Email;

                int personId = Convert.ToInt32(
                    await personCommand.ExecuteScalarAsync());

                // Insert crew-specific information.
                using var crewCommand =
                    connection.CreateCommand();

                crewCommand.Transaction = transaction;

                crewCommand.CommandText = @"
                    INSERT INTO dbo.Crew
                        (PersonID, HourlyRate,
                         EmploymentType, WeeklyHours)
                    VALUES
                        (@PersonID, @HourlyRate,
                         @EmploymentType, @WeeklyHours);";

                crewCommand.Parameters.Add(
                    "@PersonID", System.Data.SqlDbType.Int
                ).Value = personId;

                var rateParameter = crewCommand.Parameters.Add(
                    "@HourlyRate", System.Data.SqlDbType.Decimal);

                rateParameter.Precision = 10;
                rateParameter.Scale = 2;
                rateParameter.Value = crew.HourlyRate;

                crewCommand.Parameters.Add(
                    "@EmploymentType",
                    System.Data.SqlDbType.NVarChar, 8
                ).Value = crew.EmploymentType;

                crewCommand.Parameters.Add(
                    "@WeeklyHours", System.Data.SqlDbType.Int
                ).Value = crew.WeeklyHours;

                await crewCommand.ExecuteNonQueryAsync();

                // Commit both records together.
                transaction.Commit();

                return personId;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
                when (ex.Number is 2601 or 2627)
            {
                throw new InvalidOperationException(
                    "This email address already exists.", ex);
            }
        }
        // Retrieves available product categories.
        public async Task<List<string>> GetCategoriesAsync()
        {
            var categories = new List<string>();

            using var connection =
                DatabaseConnection.CreateConnection();

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT CategoryName
                FROM dbo.ProductCategories
                ORDER BY CategoryName;";

            using var reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                categories.Add(reader.GetString(0));
            }

            return categories;
        }
        // Saves vendor information and categories atomically.
        public async Task<int> AddVendorAsync(Vendor vendor)
        {
            using var connection =
                DatabaseConnection.CreateConnection();

            await connection.OpenAsync();

            using var transaction =
                connection.BeginTransaction();

            try
            {
                // Insert common person information.
                using var personCommand =
                    connection.CreateCommand();

                personCommand.Transaction = transaction;

                personCommand.CommandText = @"
                    INSERT INTO dbo.Persons
                        ([Name], Telephone, Email, [Role])
                    OUTPUT INSERTED.PersonID
                    VALUES
                        (@Name, @Telephone, @Email, N'Vendor');";

                personCommand.Parameters.Add(
                    "@Name", System.Data.SqlDbType.NVarChar, 100
                ).Value = vendor.Name;

                personCommand.Parameters.Add(
                    "@Telephone", System.Data.SqlDbType.NVarChar, 20
                ).Value = vendor.Telephone;

                personCommand.Parameters.Add(
                    "@Email", System.Data.SqlDbType.NVarChar, 255
                ).Value = vendor.Email;

                int personId = Convert.ToInt32(
                    await personCommand.ExecuteScalarAsync());

                // Insert vendor-specific information.
                using var vendorCommand =
                    connection.CreateCommand();

                vendorCommand.Transaction = transaction;

                vendorCommand.CommandText = @"
                    INSERT INTO dbo.Vendors
                        (PersonID, VendorName)
                    VALUES
                        (@PersonID, @VendorName);";

                vendorCommand.Parameters.Add(
                    "@PersonID", System.Data.SqlDbType.Int
                ).Value = personId;

                vendorCommand.Parameters.Add(
                    "@VendorName",
                    System.Data.SqlDbType.NVarChar, 120
                ).Value = vendor.VendorName;

                await vendorCommand.ExecuteNonQueryAsync();

                // Link selected product categories.
                foreach (string category in vendor.ProductCategories)
                {
                    using var categoryCommand =
                        connection.CreateCommand();

                    categoryCommand.Transaction = transaction;

                    categoryCommand.CommandText = @"
                        INSERT INTO dbo.VendorCategories
                            (PersonID, CategoryID)
                        SELECT @PersonID, CategoryID
                        FROM dbo.ProductCategories
                        WHERE CategoryName = @CategoryName;";

                    categoryCommand.Parameters.Add(
                        "@PersonID", System.Data.SqlDbType.Int
                    ).Value = personId;

                    categoryCommand.Parameters.Add(
                        "@CategoryName",
                        System.Data.SqlDbType.NVarChar, 80
                    ).Value = category;

                    int rows = await
                        categoryCommand.ExecuteNonQueryAsync();

                    if (rows != 1)
                    {
                        throw new InvalidOperationException(
                            "Invalid product category: " + category);
                    }
                }

                // Commit only when every insert succeeds.
                transaction.Commit();

                return personId;
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
                when (ex.Number is 2601 or 2627)
            {
                throw new InvalidOperationException(
                    "This email address already exists.", ex);
            }
        }
        // Retrieves full person details by PersonID.
        public async Task<Person?> GetPersonByIdAsync(int personId)
        {
            using var connection =
                DatabaseConnection.CreateConnection();

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT p.PersonID, p.[Name], p.Telephone,
                       p.Email, p.[Role],
                       pf.Fee,
                       c.HourlyRate, c.EmploymentType,
                       c.WeeklyHours, v.VendorName
                FROM dbo.Persons p
                LEFT JOIN dbo.Performers pf
                    ON p.PersonID = pf.PersonID
                LEFT JOIN dbo.Crew c
                    ON p.PersonID = c.PersonID
                LEFT JOIN dbo.Vendors v
                    ON p.PersonID = v.PersonID
                WHERE p.PersonID = @PersonID;

                SELECT g.GenreName
                FROM dbo.PerformerGenres pg
                INNER JOIN dbo.Genres g
                    ON pg.GenreID = g.GenreID
                WHERE pg.PersonID = @PersonID

                UNION ALL

                SELECT pc.CategoryName
                FROM dbo.VendorCategories vc
                INNER JOIN dbo.ProductCategories pc
                    ON vc.CategoryID = pc.CategoryID
                WHERE vc.PersonID = @PersonID;";

            command.Parameters.Add(
                "@PersonID",
                System.Data.SqlDbType.Int
            ).Value = personId;

            using var reader =
                await command.ExecuteReaderAsync();

            // Return null when the ID does not exist.
            if (!await reader.ReadAsync())
            {
                return null;
            }
            // Create the appropriate derived object.
            Person person = reader.GetString(4) switch
            {
                "Performer" => new Performer
                {
                    Fee = reader.GetDecimal(5)
                },

                "Crew" => new Crew
                {
                    HourlyRate = reader.GetDecimal(6),
                    EmploymentType = reader.GetString(7),
                    WeeklyHours = reader.GetInt32(8)
                },

                "Vendor" => new Vendor
                {
                    VendorName = reader.GetString(9)
                },

                _ => throw new InvalidOperationException(
                    "Invalid person role.")
            };

            // Populate common person information.
            person.PersonID = reader.GetInt32(0);
            person.Name = reader.GetString(1);
            person.Telephone = reader.GetString(2);
            person.Email = reader.GetString(3);

            // Read genres or product categories.
            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    string item = reader.GetString(0);

                    if (person is Performer performer)
                    {
                        performer.AddGenre(item);
                    }
                    else if (person is Vendor vendor)
                    {
                        vendor.AddCategory(item);
                    }
                }
            }

            return person;
        }
        // Updates an existing person and their role-specific details.
        public async Task UpdatePersonAsync(Person person)
        {
            using var connection =
                DatabaseConnection.CreateConnection();

            await connection.OpenAsync();

            using var transaction =
                connection.BeginTransaction();

            // Create commands belonging to the same transaction.
            SqlCommand CreateCommand(string sql)
            {
                var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = sql;

                command.Parameters.Add(
                    "@PersonID", SqlDbType.Int
                ).Value = person.PersonID;

                return command;
            }

            // Replace existing relationships with the selected items.
            async Task ReplaceLinksAsync(
                string deleteSql,
                string insertSql,
                IEnumerable<string> items)
            {
                using var deleteCommand =
                    CreateCommand(deleteSql);

                await deleteCommand.ExecuteNonQueryAsync();

                foreach (string item in items)
                {
                    using var insertCommand =
                        CreateCommand(insertSql);

                    insertCommand.Parameters.Add(
                        "@Item", SqlDbType.NVarChar, 80
                    ).Value = item;

                    if (await insertCommand.ExecuteNonQueryAsync() != 1)
                    {
                        throw new InvalidOperationException(
                            "Invalid selection: " + item);
                    }
                }
            }

            // Require an existing role-specific record.
            async Task UpdateDetailsAsync(SqlCommand command)
            {
                if (await command.ExecuteNonQueryAsync() != 1)
                {
                    throw new InvalidOperationException(
                        "Role-specific record not found.");
                }
            }

            try
            {
                // Update shared contact information.
                using var personCommand = CreateCommand(@"
                    UPDATE dbo.Persons
                    SET [Name] = @Name,
                        Telephone = @Telephone,
                        Email = @Email
                    WHERE PersonID = @PersonID
                        AND [Role] = @Role;");

                personCommand.Parameters.Add(
                    "@Name", SqlDbType.NVarChar, 100
                ).Value = person.Name;

                personCommand.Parameters.Add(
                    "@Telephone", SqlDbType.NVarChar, 20
                ).Value = person.Telephone;

                personCommand.Parameters.Add(
                    "@Email", SqlDbType.NVarChar, 255
                ).Value = person.Email;

                personCommand.Parameters.Add(
                    "@Role", SqlDbType.NVarChar, 12
                ).Value = person.Role;

                if (await personCommand.ExecuteNonQueryAsync() != 1)
                {
                    throw new InvalidOperationException(
                        "Person ID not found or role mismatch.");
                }

                // Update information according to the person's role.
                switch (person)
                {
                    case Performer performer:
                        {
                            using var command = CreateCommand(@"
                            UPDATE dbo.Performers
                            SET Fee = @Fee
                            WHERE PersonID = @PersonID;");

                            var fee = command.Parameters.Add(
                                "@Fee", SqlDbType.Decimal);

                            fee.Precision = 12;
                            fee.Scale = 2;
                            fee.Value = performer.Fee;

                            await UpdateDetailsAsync(command);

                            // Replace the performer's music genres.
                            await ReplaceLinksAsync(
                                @"DELETE FROM dbo.PerformerGenres
                              WHERE PersonID = @PersonID;",

                                @"INSERT INTO dbo.PerformerGenres
                                (PersonID, GenreID)
                              SELECT @PersonID, GenreID
                              FROM dbo.Genres
                              WHERE GenreName = @Item;",

                                performer.Genres);

                            break;
                        }

                    case Crew crew:
                        {
                            using var command = CreateCommand(@"
                            UPDATE dbo.Crew
                            SET HourlyRate = @HourlyRate,
                                EmploymentType = @EmploymentType,
                                WeeklyHours = @WeeklyHours
                            WHERE PersonID = @PersonID;");

                            var rate = command.Parameters.Add(
                                "@HourlyRate", SqlDbType.Decimal);

                            rate.Precision = 10;
                            rate.Scale = 2;
                            rate.Value = crew.HourlyRate;

                            command.Parameters.Add(
                                "@EmploymentType",
                                SqlDbType.NVarChar, 8
                            ).Value = crew.EmploymentType;

                            command.Parameters.Add(
                                "@WeeklyHours", SqlDbType.Int
                            ).Value = crew.WeeklyHours;

                            await UpdateDetailsAsync(command);

                            break;
                        }

                    case Vendor vendor:
                        {
                            using var command = CreateCommand(@"
                            UPDATE dbo.Vendors
                            SET VendorName = @VendorName
                            WHERE PersonID = @PersonID;");

                            command.Parameters.Add(
                                "@VendorName", SqlDbType.NVarChar, 120
                            ).Value = vendor.VendorName;

                            await UpdateDetailsAsync(command);

                            // Replace the vendor's product categories.
                            await ReplaceLinksAsync(
                                @"DELETE FROM dbo.VendorCategories
                              WHERE PersonID = @PersonID;",

                                @"INSERT INTO dbo.VendorCategories
                                (PersonID, CategoryID)
                              SELECT @PersonID, CategoryID
                              FROM dbo.ProductCategories
                              WHERE CategoryName = @Item;",

                                vendor.ProductCategories);

                            break;
                        }

                    default:
                        throw new ArgumentException(
                            "Unsupported person role.");
                }

                // Save all changes together.
                transaction.Commit();
            }
            catch (SqlException ex)
                when (ex.Number is 2601 or 2627)
            {
                throw new InvalidOperationException(
                    "Duplicate email or selection.", ex);
            }
        }
        // Deletes a person and related records by PersonID.
        public async Task<bool> DeletePersonAsync(int personId)
        {
            using var connection =
                DatabaseConnection.CreateConnection();

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                DELETE FROM dbo.Persons
                OUTPUT DELETED.PersonID
                WHERE PersonID = @PersonID;";

            command.Parameters.Add(
                "@PersonID",
                System.Data.SqlDbType.Int
            ).Value = personId;

            // Returns null if the person does not exist.
            object? result =
                await command.ExecuteScalarAsync();

            return result != null && result != DBNull.Value;
        }
    }
}