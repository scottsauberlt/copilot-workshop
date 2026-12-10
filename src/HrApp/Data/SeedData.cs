namespace HrApp.Data;

public static class SeedData
{
    public static void Initialize(HrDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Departments.Any())
        {
            return;
        }

        var engineering = new Department { Name = "Engineering", Description = "Builds and maintains our products." };
        var hr = new Department { Name = "Human Resources", Description = "Hiring, onboarding, and employee wellbeing." };
        var sales = new Department { Name = "Sales", Description = "Grows revenue and customer relationships." };
        var finance = new Department { Name = "Finance", Description = "Budgeting, payroll, and accounting." };

        db.Departments.AddRange(engineering, hr, sales, finance);

        db.Employees.AddRange(
            new Employee { FirstName = "Ada", LastName = "Lovelace", Email = "ada.lovelace@contoso.com", JobTitle = "Principal Engineer", Department = engineering, HireDate = new DateOnly(2018, 3, 12), Salary = 165_000m },
            new Employee { FirstName = "Grace", LastName = "Hopper", Email = "grace.hopper@contoso.com", JobTitle = "Engineering Manager", Department = engineering, HireDate = new DateOnly(2016, 7, 1), Salary = 175_000m },
            new Employee { FirstName = "Linus", LastName = "Torvalds", Email = "linus.torvalds@contoso.com", JobTitle = "Software Engineer", Department = engineering, HireDate = new DateOnly(2024, 1, 15), Salary = 120_000m },
            new Employee { FirstName = "Maya", LastName = "Angelou", Email = "maya.angelou@contoso.com", JobTitle = "HR Director", Department = hr, HireDate = new DateOnly(2017, 9, 4), Salary = 140_000m },
            new Employee { FirstName = "Oprah", LastName = "Winfrey", Email = "oprah.winfrey@contoso.com", JobTitle = "Recruiter", Department = hr, HireDate = new DateOnly(2025, 2, 10), Salary = 78_000m },
            new Employee { FirstName = "Zig", LastName = "Ziglar", Email = "zig.ziglar@contoso.com", JobTitle = "Account Executive", Department = sales, HireDate = new DateOnly(2021, 5, 20), Salary = 95_000m },
            new Employee { FirstName = "Mary", LastName = "Kay", Email = "mary.kay@contoso.com", JobTitle = "Sales Manager", Department = sales, HireDate = new DateOnly(2019, 11, 3), Salary = 125_000m, IsActive = false },
            new Employee { FirstName = "Warren", LastName = "Buffett", Email = "warren.buffett@contoso.com", JobTitle = "Financial Analyst", Department = finance, HireDate = new DateOnly(2025, 6, 2), Salary = 98_000m });

        db.SaveChanges();
    }
}
