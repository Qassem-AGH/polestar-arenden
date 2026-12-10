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

    // Påhittade ärenden, så att webbappen inte är tom första gången den öppnas.
    // Körs bara när det inte finns några ärenden. Alla chassinummer börjar med FAKE.
    public static void SeedDemoCases(AppDbContext db)
    {
        if (db.Cases.Any())
            return;

        var erik = db.Users.Single(u => u.Email == "erik@goteborg.verkstad.test");
        var maria = db.Users.Single(u => u.Email == "maria@molndal.verkstad.test");
        var sara = db.Users.Single(u => u.Email == "sara@arenden.test");
        var johan = db.Users.Single(u => u.Email == "johan@arenden.test");
        var now = DateTime.UtcNow;

        // Två ärenden i kön. Bilen står kvar i det andra, så det ligger överst.
        var battery = NewCase(erik, 1, "Polestar 2", 45000, "Batteri",
            "Räckvidden har sjunkit kraftigt. Batteritestet visar fel i en cellmodul.", 14500m, CaseTypes.Warranty, false);
        Submit(battery, erik, now.AddDays(-2));

        var charging = NewCase(maria, 2, "Polestar 4", 12000, "Laddning",
            "Bilen laddar inte med typ 2-kabel. Felkod P0D2A.", 9800m, CaseTypes.Warranty, true);
        Submit(charging, maria, now.AddHours(-20));

        // Över 20 000 kr: väntar på teamledaren.
        var screen = NewCase(erik, 3, "Polestar 3", 31000, "Elektronik",
            "Mittskärmen startar om flera gånger per dag. Mjukvaran är uppdaterad utan resultat.", 23500m, CaseTypes.Warranty, true);
        Submit(screen, erik, now.AddDays(-1));
        Decide(screen, sara, DecisionOutcomes.Approved, CaseTypes.Warranty, 23500m,
            "Felet täcks av garantin. Bilen är tre år och felet är känt för modellen.", now.AddHours(-3));

        // Beslutade ärenden.
        var goodwill = NewCase(maria, 4, "Polestar 2", 62000, "Batteri",
            "Batteriet laddar långsamt i kyla. Garantin har gått ut för den här delen.", 12000m, CaseTypes.Goodwill, false);
        Submit(goodwill, maria, now.AddDays(-6));
        Decide(goodwill, sara, DecisionOutcomes.PartiallyApproved, CaseTypes.Goodwill, 8000m,
            "Bilen är fyra år och har gått 62 000 km. Polestar betalar en del av kostnaden som goodwill.", now.AddDays(-5));

        var drive = NewCase(erik, 5, "Polestar 3", 28000, "Drivlina",
            "Det knackar från bakaxeln vid acceleration.", 6200m, CaseTypes.Warranty, false);
        Submit(drive, erik, now.AddDays(-8));
        Decide(drive, sara, DecisionOutcomes.Approved, CaseTypes.Warranty, 6200m,
            "Felet täcks av garantin för drivlinan.", now.AddDays(-7));

        var body = NewCase(erik, 6, "Polestar 2", 54000, "Kaross",
            "Bucklor och repor på framskärmen.", 4000m, CaseTypes.Warranty, false);
        Submit(body, erik, now.AddDays(-4));
        Decide(body, sara, DecisionOutcomes.Rejected, CaseTypes.Warranty, 0m,
            "Skadan beror på en olycka och täcks inte av garantin.", now.AddDays(-3));

        // Över 20 000 kr och godkänt av teamledaren. Visar hela flödet i historiken.
        var motor = NewCase(erik, 7, "Polestar 4", 9000, "Drivlina",
            "Elmotorn låter och tappar kraft i uppförsbacke.", 28000m, CaseTypes.Warranty, true);
        Submit(motor, erik, now.AddDays(-10));
        Decide(motor, sara, DecisionOutcomes.Approved, CaseTypes.Warranty, 28000m,
            "Felet täcks av garantin. Motorn byts.", now.AddDays(-9));
        ApproveByTeamLeader(motor, johan, now.AddDays(-9).AddHours(4));

        // Ett utkast som bara verkstaden ser.
        var draft = NewCase(erik, 8, "Polestar 4", 3000, "Laddning",
            "Laddluckan öppnas inte ibland.", 3500m, CaseTypes.Warranty, false);
        draft.Events.Add(new CaseEvent { User = erik, ToStatus = CaseStatus.Draft, CreatedAt = now.AddHours(-1) });
        draft.CreatedAt = now.AddHours(-1);

        db.Cases.AddRange(battery, charging, screen, goodwill, drive, body, motor, draft);
        db.SaveChanges();
    }

    private static Case NewCase(User advisor, int number, string carModel, int mileage, string faultType,
        string description, decimal estimatedCost, string proposedType, bool carAtWorkshop)
    {
        return new Case
        {
            WorkshopId = advisor.WorkshopId!.Value,
            CreatedBy = advisor,
            Vin = $"FAKE{number:0000000000000}",
            CarModel = carModel,
            Mileage = mileage,
            FaultType = faultType,
            FaultDescription = description,
            EstimatedCost = estimatedCost,
            ProposedType = proposedType,
            CarAtWorkshop = carAtWorkshop,
            Status = CaseStatus.Draft,
        };
    }

    private static void Submit(Case theCase, User advisor, DateTime at)
    {
        theCase.Status = CaseStatus.Submitted;
        theCase.CreatedAt = at;
        theCase.SubmittedAt = at;
        theCase.Events.Add(new CaseEvent { User = advisor, ToStatus = CaseStatus.Submitted, CreatedAt = at });
    }

    // Samma regler som i DecisionService: över 20 000 kr väntar beslutet på teamledaren.
    private static void Decide(Case theCase, User handler, string outcome, string type, decimal amount,
        string motivation, DateTime at)
    {
        var newStatus = amount > 20_000m ? CaseStatus.AwaitingTeamLeader : CaseStatus.Decided;

        theCase.Decisions.Add(new Decision
        {
            Handler = handler,
            Outcome = outcome,
            Type = type,
            ApprovedAmount = amount,
            Motivation = motivation,
            DecidedAt = at,
        });
        theCase.Events.Add(new CaseEvent
        {
            User = handler,
            FromStatus = theCase.Status,
            ToStatus = newStatus,
            Note = $"{outcome}, {amount:0} kr",
            CreatedAt = at,
        });

        theCase.Status = newStatus;
        theCase.DecidedType = type;
    }

    private static void ApproveByTeamLeader(Case theCase, User teamLeader, DateTime at)
    {
        var decision = theCase.Decisions[^1];
        decision.TeamLeader = teamLeader;
        decision.TeamLeaderApprovedAt = at;

        theCase.Events.Add(new CaseEvent
        {
            User = teamLeader,
            FromStatus = theCase.Status,
            ToStatus = CaseStatus.Decided,
            CreatedAt = at,
        });
        theCase.Status = CaseStatus.Decided;
    }
}
