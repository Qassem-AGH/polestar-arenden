using Microsoft.AspNetCore.Identity;
using PolestarArenden.Api.Models;

namespace PolestarArenden.Api.Data;

public static class DbSeeder
{
    // Samma lösenord för alla testkonton. Står i README.
    public const string TestPassword = "Test123!";

    public static void Seed(AppDbContext db)
    {
        if (db.Users.Any())
            return;

        var goteborg = new Workshop { Name = "Verkstad Göteborg", City = "Göteborg" };
        var molndal = new Workshop { Name = "Verkstad Mölndal", City = "Mölndal" };
        db.Workshops.AddRange(goteborg, molndal);

        var users = new List<User>
        {
            new() { Name = "Erik Andersson", Email = "erik@goteborg.verkstad.test", Role = Roles.WorkshopAdvisor, Workshop = goteborg },
            new() { Name = "Maria Nilsson", Email = "maria@molndal.verkstad.test", Role = Roles.WorkshopAdvisor, Workshop = molndal },
            new() { Name = "Sara Lindberg", Email = "sara@arenden.test", Role = Roles.Handler },
            new() { Name = "Johan Karlsson", Email = "johan@arenden.test", Role = Roles.TeamLeader },
        };

        var hasher = new PasswordHasher<User>();
        foreach (var user in users)
            user.PasswordHash = hasher.HashPassword(user, TestPassword);

        db.Users.AddRange(users);
        db.SaveChanges();
    }
}