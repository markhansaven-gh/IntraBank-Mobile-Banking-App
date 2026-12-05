using IntraBank.Models;
using Microsoft.EntityFrameworkCore;
using PasswordHashing = IntraBank.Hashing.Hashing;

namespace IntraBank.Data
{
    public static class IntraBankDbSeedingScript
    {
        public static async Task SeedAsync(
            IntraBankDbContext intraBankDbContext)
        {
            Guid jasonCustomerID = Guid.Parse(
                "10000000-0000-0000-0000-000000000001");
            Guid aliciaCustomerID = Guid.Parse(
                "10000000-0000-0000-0000-000000000002");
            Guid danielCustomerID = Guid.Parse(
                "10000000-0000-0000-0000-000000000003");
            Guid priyaCustomerID = Guid.Parse(
                "10000000-0000-0000-0000-000000000004");
            Guid marcusCustomerID = Guid.Parse(
                "10000000-0000-0000-0000-000000000005");

            Guid[] seedCustomerIDs =
            {
                jasonCustomerID,
                aliciaCustomerID,
                danielCustomerID,
                priyaCustomerID,
                marcusCustomerID
            };

            int existingSeedCustomerCount =
                await intraBankDbContext.Customers.CountAsync(
                    customer => seedCustomerIDs.Contains(
                        customer.CustomerID));

            if (existingSeedCustomerCount == seedCustomerIDs.Length)
            {
                return;
            }

            if (existingSeedCustomerCount > 0)
            {
                throw new InvalidOperationException(
                    "Only part of the IntraBank development seed data exists. " +
                    "Remove the partial seed data before running the seeder again.");
            }

            Guid jasonUserAccountID = Guid.Parse(
                "20000000-0000-0000-0000-000000000001");
            Guid aliciaUserAccountID = Guid.Parse(
                "20000000-0000-0000-0000-000000000002");
            Guid danielUserAccountID = Guid.Parse(
                "20000000-0000-0000-0000-000000000003");
            Guid priyaUserAccountID = Guid.Parse(
                "20000000-0000-0000-0000-000000000004");
            Guid marcusUserAccountID = Guid.Parse(
                "20000000-0000-0000-0000-000000000005");

            Guid jasonCheckingAccountID = Guid.Parse(
                "40000000-0000-0000-0000-000000000001");
            Guid jasonSavingsAccountID = Guid.Parse(
                "40000000-0000-0000-0000-000000000002");
            Guid aliciaCheckingAccountID = Guid.Parse(
                "40000000-0000-0000-0000-000000000003");
            Guid danielCheckingAccountID = Guid.Parse(
                "40000000-0000-0000-0000-000000000004");
            Guid danielSavingsAccountID = Guid.Parse(
                "40000000-0000-0000-0000-000000000005");
            Guid priyaCheckingAccountID = Guid.Parse(
                "40000000-0000-0000-0000-000000000006");
            Guid priyaSavingsAccountID = Guid.Parse(
                "40000000-0000-0000-0000-000000000007");
            Guid marcusCheckingAccountID = Guid.Parse(
                "40000000-0000-0000-0000-000000000008");

            Customer[] customers =
            {
                new Customer
                {
                    CustomerID = jasonCustomerID,
                    Name = "Jason Sanders",
                    TimeCreated = UtcDate(2024, 1, 10, 14, 30)
                },
                new Customer
                {
                    CustomerID = aliciaCustomerID,
                    Name = "Alicia Morgan",
                    TimeCreated = UtcDate(2024, 3, 15, 16, 0)
                },
                new Customer
                {
                    CustomerID = danielCustomerID,
                    Name = "Daniel Kim",
                    TimeCreated = UtcDate(2024, 6, 1, 13, 15)
                },
                new Customer
                {
                    CustomerID = priyaCustomerID,
                    Name = "Priya Patel",
                    TimeCreated = UtcDate(2024, 9, 20, 15, 45)
                },
                new Customer
                {
                    CustomerID = marcusCustomerID,
                    Name = "Marcus Johnson",
                    TimeCreated = UtcDate(2025, 2, 12, 17, 20)
                }
            };

            const string developmentPassword = "IntraBankTest!2026";

            UserAccount[] userAccounts =
            {
                new UserAccount
                {
                    UserAccountID = jasonUserAccountID,
                    CustomerItBelongsToID = jasonCustomerID,
                    UserAccountLoginName = "jason.sanders",
                    PasswordHash = PasswordHashing.HashPasswordString(
                        developmentPassword)
                },
                new UserAccount
                {
                    UserAccountID = aliciaUserAccountID,
                    CustomerItBelongsToID = aliciaCustomerID,
                    UserAccountLoginName = "alicia.morgan",
                    PasswordHash = PasswordHashing.HashPasswordString(
                        developmentPassword)
                },
                new UserAccount
                {
                    UserAccountID = danielUserAccountID,
                    CustomerItBelongsToID = danielCustomerID,
                    UserAccountLoginName = "daniel.kim",
                    PasswordHash = PasswordHashing.HashPasswordString(
                        developmentPassword)
                },
                new UserAccount
                {
                    UserAccountID = priyaUserAccountID,
                    CustomerItBelongsToID = priyaCustomerID,
                    UserAccountLoginName = "priya.patel",
                    PasswordHash = PasswordHashing.HashPasswordString(
                        developmentPassword)
                },
                new UserAccount
                {
                    UserAccountID = marcusUserAccountID,
                    CustomerItBelongsToID = marcusCustomerID,
                    UserAccountLoginName = "marcus.johnson",
                    PasswordHash = PasswordHashing.HashPasswordString(
                        developmentPassword)
                }
            };

            ProfilePic[] profilePics =
            {
                CreateProfilePic(
                    "30000000-0000-0000-0000-000000000001",
                    jasonUserAccountID,
                    "/profile-images/ProfilePic_JasonSanders.webp"),
                CreateProfilePic(
                    "30000000-0000-0000-0000-000000000002",
                    aliciaUserAccountID,
                    "/profile-images/ProfilePic_AliciaMorgan.webp"),
                CreateProfilePic(
                    "30000000-0000-0000-0000-000000000003",
                    danielUserAccountID,
                    "/profile-images/ProfilePic_DanielKim.webp"),
                CreateProfilePic(
                    "30000000-0000-0000-0000-000000000004",
                    priyaUserAccountID,
                    "/profile-images/ProfilePic_PriyaPatel.webp"),
                CreateProfilePic(
                    "30000000-0000-0000-0000-000000000005",
                    marcusUserAccountID,
                    "/profile-images/ProfilePic_MarcusJohnson.webp")
            };

            BankAccount[] bankAccounts =
            {
                CreateBankAccount(
                    jasonCheckingAccountID,
                    jasonCustomerID,
                    BankAccount.BankAccountType.Checking,
                    UtcDate(2024, 1, 10, 14, 45)),
                CreateBankAccount(
                    jasonSavingsAccountID,
                    jasonCustomerID,
                    BankAccount.BankAccountType.Savings,
                    UtcDate(2024, 1, 10, 14, 50)),
                CreateBankAccount(
                    aliciaCheckingAccountID,
                    aliciaCustomerID,
                    BankAccount.BankAccountType.Checking,
                    UtcDate(2024, 3, 15, 16, 15)),
                CreateBankAccount(
                    danielCheckingAccountID,
                    danielCustomerID,
                    BankAccount.BankAccountType.Checking,
                    UtcDate(2024, 6, 1, 13, 30)),
                CreateBankAccount(
                    danielSavingsAccountID,
                    danielCustomerID,
                    BankAccount.BankAccountType.Savings,
                    UtcDate(2024, 6, 1, 13, 35)),
                CreateBankAccount(
                    priyaCheckingAccountID,
                    priyaCustomerID,
                    BankAccount.BankAccountType.Checking,
                    UtcDate(2024, 9, 20, 16, 0)),
                CreateBankAccount(
                    priyaSavingsAccountID,
                    priyaCustomerID,
                    BankAccount.BankAccountType.Savings,
                    UtcDate(2024, 9, 20, 16, 5)),
                CreateBankAccount(
                    marcusCheckingAccountID,
                    marcusCustomerID,
                    BankAccount.BankAccountType.Checking,
                    UtcDate(2025, 2, 12, 17, 35))
            };

            AccountTransaction[] accountTransactions =
            {
                CreateTransaction(1, jasonCheckingAccountID, 2500.00m,
                    UtcDate(2026, 1, 3, 14, 0),
                    "Employer payroll direct deposit received.",
                    "IB-SEED-2026-0001"),
                CreateTransaction(2, jasonCheckingAccountID, -125.45m,
                    UtcDate(2026, 1, 5, 18, 20),
                    "Weekly household grocery purchase completed.",
                    "IB-SEED-2026-0002"),
                CreateTransaction(3, jasonCheckingAccountID, -72.18m,
                    UtcDate(2026, 1, 7, 15, 10),
                    "Monthly electric utility payment processed.",
                    "IB-SEED-2026-0003"),
                CreateTransaction(4, jasonCheckingAccountID, -900.00m,
                    UtcDate(2026, 1, 8, 13, 30),
                    "Monthly residential rent payment processed.",
                    "IB-SEED-2026-0004"),

                CreateTransaction(5, jasonSavingsAccountID, 500.00m,
                    UtcDate(2026, 1, 4, 16, 0),
                    "Transfer received from personal checking account.",
                    "IB-SEED-2026-0005"),
                CreateTransaction(6, jasonSavingsAccountID, 250.00m,
                    UtcDate(2026, 1, 18, 16, 0),
                    "Additional transfer received for monthly savings.",
                    "IB-SEED-2026-0006"),
                CreateTransaction(7, jasonSavingsAccountID, 15.42m,
                    UtcDate(2026, 1, 31, 23, 0),
                    "Monthly savings account interest was credited.",
                    "IB-SEED-2026-0007"),

                CreateTransaction(8, aliciaCheckingAccountID, 3200.00m,
                    UtcDate(2026, 1, 2, 14, 0),
                    "Employer payroll direct deposit received.",
                    "IB-SEED-2026-0008"),
                CreateTransaction(9, aliciaCheckingAccountID, -1450.00m,
                    UtcDate(2026, 1, 3, 12, 0),
                    "Monthly residential rent payment processed.",
                    "IB-SEED-2026-0009"),
                CreateTransaction(10, aliciaCheckingAccountID, -86.34m,
                    UtcDate(2026, 1, 6, 19, 15),
                    "Neighborhood grocery store purchase completed.",
                    "IB-SEED-2026-0010"),
                CreateTransaction(11, aliciaCheckingAccountID, -120.00m,
                    UtcDate(2026, 1, 10, 15, 30),
                    "Combined water and electric utility payment.",
                    "IB-SEED-2026-0011"),
                CreateTransaction(12, aliciaCheckingAccountID, -54.99m,
                    UtcDate(2026, 1, 12, 11, 45),
                    "Monthly home internet service payment processed.",
                    "IB-SEED-2026-0012"),

                CreateTransaction(13, danielCheckingAccountID, 2800.00m,
                    UtcDate(2026, 1, 3, 14, 0),
                    "Employer payroll direct deposit received.",
                    "IB-SEED-2026-0013"),
                CreateTransaction(14, danielCheckingAccountID, -1100.00m,
                    UtcDate(2026, 1, 5, 12, 30),
                    "Monthly home mortgage payment was processed.",
                    "IB-SEED-2026-0014"),
                CreateTransaction(15, danielCheckingAccountID, -64.25m,
                    UtcDate(2026, 1, 8, 17, 10),
                    "Vehicle fuel purchase at local service station.",
                    "IB-SEED-2026-0015"),
                CreateTransaction(16, danielCheckingAccountID, -210.75m,
                    UtcDate(2026, 1, 11, 20, 5),
                    "Household grocery and supply purchase completed.",
                    "IB-SEED-2026-0016"),

                CreateTransaction(17, danielSavingsAccountID, 800.00m,
                    UtcDate(2026, 1, 4, 15, 0),
                    "Transfer received from personal checking account.",
                    "IB-SEED-2026-0017"),
                CreateTransaction(18, danielSavingsAccountID, 23.18m,
                    UtcDate(2026, 1, 31, 23, 0),
                    "Monthly savings account interest was credited.",
                    "IB-SEED-2026-0018"),

                CreateTransaction(19, priyaCheckingAccountID, 4100.00m,
                    UtcDate(2026, 1, 2, 14, 0),
                    "Employer payroll direct deposit received.",
                    "IB-SEED-2026-0019"),
                CreateTransaction(20, priyaCheckingAccountID, -1600.00m,
                    UtcDate(2026, 1, 3, 12, 0),
                    "Monthly residential rent payment processed.",
                    "IB-SEED-2026-0020"),
                CreateTransaction(21, priyaCheckingAccountID, -132.66m,
                    UtcDate(2026, 1, 6, 18, 30),
                    "Weekly household grocery purchase completed.",
                    "IB-SEED-2026-0021"),
                CreateTransaction(22, priyaCheckingAccountID, -48.30m,
                    UtcDate(2026, 1, 9, 8, 15),
                    "Monthly public transportation pass purchased.",
                    "IB-SEED-2026-0022"),
                CreateTransaction(23, priyaCheckingAccountID, -95.00m,
                    UtcDate(2026, 1, 11, 10, 30),
                    "Monthly mobile telephone service payment processed.",
                    "IB-SEED-2026-0023"),
                CreateTransaction(24, priyaCheckingAccountID, -220.00m,
                    UtcDate(2026, 1, 14, 16, 20),
                    "Monthly automobile insurance premium was paid.",
                    "IB-SEED-2026-0024"),

                CreateTransaction(25, priyaSavingsAccountID, 1000.00m,
                    UtcDate(2026, 1, 4, 15, 0),
                    "Transfer received from personal checking account.",
                    "IB-SEED-2026-0025"),
                CreateTransaction(26, priyaSavingsAccountID, 500.00m,
                    UtcDate(2026, 1, 18, 15, 0),
                    "Additional transfer received for monthly savings.",
                    "IB-SEED-2026-0026"),
                CreateTransaction(27, priyaSavingsAccountID, -300.00m,
                    UtcDate(2026, 1, 22, 17, 30),
                    "Emergency withdrawal transferred to checking account.",
                    "IB-SEED-2026-0027"),
                CreateTransaction(28, priyaSavingsAccountID, 18.72m,
                    UtcDate(2026, 1, 31, 23, 0),
                    "Monthly savings account interest was credited.",
                    "IB-SEED-2026-0028"),

                CreateTransaction(29, marcusCheckingAccountID, 3600.00m,
                    UtcDate(2026, 1, 3, 14, 0),
                    "Employer payroll direct deposit received.",
                    "IB-SEED-2026-0029"),
                CreateTransaction(30, marcusCheckingAccountID, -1300.00m,
                    UtcDate(2026, 1, 4, 12, 0),
                    "Monthly residential rent payment processed.",
                    "IB-SEED-2026-0030"),
                CreateTransaction(31, marcusCheckingAccountID, -98.45m,
                    UtcDate(2026, 1, 7, 19, 0),
                    "Weekly household grocery purchase completed.",
                    "IB-SEED-2026-0031"),
                CreateTransaction(32, marcusCheckingAccountID, -75.00m,
                    UtcDate(2026, 1, 10, 15, 45),
                    "Monthly electric utility payment processed.",
                    "IB-SEED-2026-0032"),
                CreateTransaction(33, marcusCheckingAccountID, -44.50m,
                    UtcDate(2026, 1, 13, 9, 30),
                    "Monthly digital subscription services were renewed.",
                    "IB-SEED-2026-0033")
            };

            await intraBankDbContext.Customers.AddRangeAsync(customers);
            await intraBankDbContext.UserAccounts.AddRangeAsync(userAccounts);
            await intraBankDbContext.ProfilePics.AddRangeAsync(profilePics);
            await intraBankDbContext.BankAccounts.AddRangeAsync(bankAccounts);
            await intraBankDbContext.AccountTransactions.AddRangeAsync(
                accountTransactions);

            await intraBankDbContext.SaveChangesAsync();
        }

        private static ProfilePic CreateProfilePic(
            string profilePicID,
            Guid userAccountItBelongsToID,
            string imageURL)
        {
            return new ProfilePic
            {
                ProfilePicID = Guid.Parse(profilePicID),
                UserAccountItBelongsToID = userAccountItBelongsToID,
                ImageURL = imageURL
            };
        }

        private static BankAccount CreateBankAccount(
            Guid bankAccountID,
            Guid customerItBelongsToID,
            BankAccount.BankAccountType bankAccountType,
            DateTime timeCreated)
        {
            return new BankAccount
            {
                BankAccountID = bankAccountID,
                CustomerItBelongsToID = customerItBelongsToID,
                bankAccountType = bankAccountType,
                TimeCreated = timeCreated
            };
        }

        private static AccountTransaction CreateTransaction(
            int transactionNumber,
            Guid bankAccountItBelongsToID,
            decimal amount,
            DateTime timeItHappened,
            string description,
            string trackingNumber)
        {
            string transactionID =
                $"50000000-0000-0000-0000-{transactionNumber:D12}";

            return new AccountTransaction
            {
                AccountTransactionID = Guid.Parse(transactionID),
                BankAccountItBelongsToID = bankAccountItBelongsToID,
                Amount = amount,
                TimeItHappened = timeItHappened,
                Description = description,
                TrackingNumber = trackingNumber
            };
        }

        private static DateTime UtcDate(
            int year,
            int month,
            int day,
            int hour,
            int minute)
        {
            return new DateTime(
                year,
                month,
                day,
                hour,
                minute,
                0,
                DateTimeKind.Utc);
        }
    }
}
